namespace Analysis.Models;

/// <summary>Результат проверки с идентификатором документа и временем регистрации.</summary>
public class ReportItem
{
    public Guid DocumentId { get; set; }
    public string Student { get; set; } = string.Empty;
    public bool IsPlagiarized { get; set; }
    public string Assignment { get; set; } = string.Empty;
    public string Hash { get; set; } = string.Empty;
    public DateTimeOffset SubmittedAt { get; set; }
    public string Status => "Processed";
}
