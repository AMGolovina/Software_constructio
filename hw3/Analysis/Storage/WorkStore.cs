using Analysis.Models;
using Microsoft.Data.Sqlite;

namespace Analysis.Storage;

/// <summary>Сохраняет факты сдачи и отчёты в SQLite. Проверка дубликата и запись выполняются атомарно.</summary>
public class WorkStore
{
    private readonly string _connectionString;

    public WorkStore(IConfiguration configuration)
    {
        string directory = configuration["DataDirectory"] ?? Path.Combine(Directory.GetCurrentDirectory(), "data");
        Directory.CreateDirectory(directory);
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(directory, "reports.db"),
            DefaultTimeout = 30
        }.ToString();
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS reports (
                document_id TEXT PRIMARY KEY, student TEXT NOT NULL, assignment TEXT NOT NULL,
                submitted_at TEXT NOT NULL, hash TEXT NOT NULL, plagiarized INTEGER NOT NULL,
                word_cloud TEXT NOT NULL
            );
            CREATE INDEX IF NOT EXISTS reports_assignment_hash ON reports(assignment, hash);
            """;
        command.ExecuteNonQuery();
    }

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    public ReportItem Save(AnalysisRequest request, string hash, string cloud)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction(deferred: false);
        using var check = connection.CreateCommand();
        check.Transaction = transaction;
        check.CommandText = "SELECT * FROM reports WHERE document_id = $id";
        check.Parameters.AddWithValue("$id", request.DocumentId.ToString());
        ReportItem? existing;
        using (var reader = check.ExecuteReader()) existing = reader.Read() ? Read(reader) : null;
        if (existing != null)
        {
            if (existing.Student != request.Submitter || existing.Assignment != request.AssignmentCode || existing.Hash != hash)
                throw new InvalidOperationException("Этот документ уже зарегистрирован с другими данными.");
            transaction.Commit();
            return existing;
        }

        using var duplicate = connection.CreateCommand();
        duplicate.Transaction = transaction;
        duplicate.CommandText = """
            SELECT EXISTS(SELECT 1 FROM reports WHERE assignment = $assignment AND hash = $hash AND student <> $student)
            """;
        duplicate.Parameters.AddWithValue("$assignment", request.AssignmentCode);
        duplicate.Parameters.AddWithValue("$hash", hash);
        duplicate.Parameters.AddWithValue("$student", request.Submitter);
        bool plagiarized = Convert.ToInt64(duplicate.ExecuteScalar()) == 1;
        var item = new ReportItem
        {
            DocumentId = request.DocumentId,
            Student = request.Submitter,
            Assignment = request.AssignmentCode,
            SubmittedAt = DateTimeOffset.UtcNow,
            Hash = hash,
            IsPlagiarized = plagiarized
        };
        using var insert = connection.CreateCommand();
        insert.Transaction = transaction;
        insert.CommandText = "INSERT INTO reports VALUES($id,$student,$assignment,$at,$hash,$plagiarized,$cloud)";
        insert.Parameters.AddWithValue("$id", item.DocumentId.ToString());
        insert.Parameters.AddWithValue("$student", item.Student);
        insert.Parameters.AddWithValue("$assignment", item.Assignment);
        insert.Parameters.AddWithValue("$at", item.SubmittedAt.ToString("O"));
        insert.Parameters.AddWithValue("$hash", item.Hash);
        insert.Parameters.AddWithValue("$plagiarized", item.IsPlagiarized);
        insert.Parameters.AddWithValue("$cloud", cloud);
        insert.ExecuteNonQuery();
        transaction.Commit();
        return item;
    }

    public List<ReportItem> GetAll(string assignment)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM reports WHERE assignment = $assignment ORDER BY submitted_at, rowid";
        command.Parameters.AddWithValue("$assignment", assignment);
        using var reader = command.ExecuteReader();
        var reports = new List<ReportItem>();
        while (reader.Read()) reports.Add(Read(reader));
        return reports;
    }

    public string? GetCloud(Guid id)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT word_cloud FROM reports WHERE document_id=$id";
        command.Parameters.AddWithValue("$id", id.ToString());
        return command.ExecuteScalar() as string;
    }

    private static ReportItem Read(SqliteDataReader reader) => new ReportItem
    {
        DocumentId = Guid.Parse(reader.GetString(0)), Student = reader.GetString(1),
        Assignment = reader.GetString(2), SubmittedAt = DateTimeOffset.Parse(reader.GetString(3)),
        Hash = reader.GetString(4), IsPlagiarized = reader.GetBoolean(5)
    };
}
