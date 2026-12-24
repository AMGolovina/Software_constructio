using System.Globalization;
using System.Text;
using Microsoft.VisualBasic.FileIO;
using FinantialAccounting.Domain;
using FinantialAccounting.Export;

namespace FinantialAccounting.Import;

public class CsvImporter : DataImporter
{
    public override string Extension => ".csv";
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    protected override FinanceSnapshot ParseData(string data)
    {
        FinanceSnapshot snapshot = new();
        using var parser = new TextFieldParser(new StringReader(data))
        {
            HasFieldsEnclosedInQuotes = true,
            TrimWhiteSpace = false
        };
        parser.SetDelimiters(",");
        while (!parser.EndOfData)
        {
            string[] fields = parser.ReadFields() ?? throw new FormatException("Пустая строка.");
            switch (fields[0])
            {
                case "FinanceSnapshot" when fields.Length == 1: break;
                case "Account" when fields.Length == 5:
                    snapshot.Accounts.Add(new(Int(fields[1]), fields[2], Money(fields[3]), Money(fields[4])));
                    break;
                case "Category" when fields.Length == 4:
                    snapshot.Categories.Add(new(Int(fields[1]), Enum.Parse<CategoryType>(fields[2]), fields[3]));
                    break;
                case "Operation" when fields.Length == 8:
                    snapshot.Operations.Add(new(Int(fields[1]), Enum.Parse<CategoryType>(fields[2]), Int(fields[3]),
                        Money(fields[4]), DateTime.ParseExact(fields[5], "yyyy-MM-dd", Culture), fields[6], Int(fields[7])));
                    break;
                default: throw new FormatException("Некорректная запись CSV.");
            }
        }
        return snapshot;
    }

    public override string ExportData(FinanceSnapshot snapshot)
    {
        StringBuilder builder = new();
        builder.AppendLine("FinanceSnapshot");
        foreach (var row in snapshot.Accounts)
            builder.AppendLine(Join("Account", row.Id, row.Name, row.OpeningBalance, row.Balance));
        foreach (var row in snapshot.Categories)
            builder.AppendLine(Join("Category", row.Id, row.Type, row.Name));
        foreach (var row in snapshot.Operations)
            builder.AppendLine(Join("Operation", row.Id, row.Type, row.BankAccountId, row.Amount,
                row.Date.ToString("yyyy-MM-dd", Culture), row.Description, row.CategoryId));
        return builder.ToString();
    }

    private static int Int(string value) => int.Parse(value, Culture);
    private static decimal Money(string value) => decimal.Parse(value, NumberStyles.Number, Culture);
    private static string Join(params object[] values) => string.Join(",", values.Select(value =>
        "\"" + (Convert.ToString(value, Culture) ?? "").Replace("\"", "\"\"") + "\""));
}
