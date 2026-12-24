using FinantialAccounting.Export;
using FinantialAccounting.Facades;

namespace FinantialAccounting.Import;

/// <summary>Шаблонный метод и взаимозаменяемый формат: чтение, проверка, разбор и единое применение.</summary>
public abstract class DataImporter
{
    public abstract string Extension { get; }
    public void ImportData(string data, FinanceDataFacade facade)
    {
        if (string.IsNullOrWhiteSpace(data)) throw new FormatException("Файл пуст.");
        FinanceSnapshot parsed = ParseData(data);
        facade.Replace(parsed);
    }

    protected abstract FinanceSnapshot ParseData(string data);
    public abstract string ExportData(FinanceSnapshot snapshot);
}
