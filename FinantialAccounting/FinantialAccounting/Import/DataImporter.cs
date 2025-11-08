namespace FinantialAccounting.Import;

public abstract class DataImporter
{
    public void ImportData(string data)
    {
        Console.WriteLine("[Import] Начало импорта...");
        if (!ValidateData(data)) { Console.WriteLine("[Import] Данные не валидны"); return; }
        var parsed = ParseData(data);
        ProcessData(parsed);
        FinalizeImport();
        Console.WriteLine("[Import] Готово");
    }

    protected virtual bool ValidateData(string data) => !string.IsNullOrWhiteSpace(data);

    protected abstract Dictionary<string, object> ParseData(string data);

    protected virtual void ProcessData(Dictionary<string, object> parsed) => Console.WriteLine($"[Import] Обработка {parsed.Count} групп");

    protected virtual void FinalizeImport() => Console.WriteLine("[Import] Финализация");
}