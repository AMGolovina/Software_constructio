namespace FinantialAccounting.Import;

public class CsvImporter : DataImporter
{
    protected override bool ValidateData(string data) => base.ValidateData(data) && data.Contains(",");

    protected override Dictionary<string, object> ParseData(string data)
    {
        var dict = new Dictionary<string, object>()
        {
            ["accounts"] = new List<string>(),
            ["categories"] = new List<string>(),
            ["operations"] = new List<string>()
        };
        var lines = data.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (var line in lines)
        {
            if (line.StartsWith("Account,")) ((List<string>)dict["accounts"]).Add(line);
            else if (line.StartsWith("Category,")) ((List<string>)dict["categories"]).Add(line);
            else if (line.StartsWith("Operation,")) ((List<string>)dict["operations"]).Add(line);
        }
        return dict;
    }
}