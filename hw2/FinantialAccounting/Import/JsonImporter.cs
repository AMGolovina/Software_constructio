using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using FinantialAccounting.Export;

namespace FinantialAccounting.Import;

public class JsonImporter : DataImporter
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    };

    public override string Extension => ".json";
    protected override FinanceSnapshot ParseData(string data) =>
        JsonSerializer.Deserialize<FinanceSnapshot>(data, Options) ?? throw new FormatException("Нет данных JSON.");
    public override string ExportData(FinanceSnapshot snapshot) => JsonSerializer.Serialize(snapshot, Options);
}
