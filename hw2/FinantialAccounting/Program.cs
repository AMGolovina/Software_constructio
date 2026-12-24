using Microsoft.Extensions.DependencyInjection;
using FinantialAccounting.Domain;
using FinantialAccounting.Repositories;
using FinantialAccounting.Factories;
using FinantialAccounting.Facades;
using FinantialAccounting.Import;
using FinantialAccounting.Commands;
using System.Globalization;

namespace FinantialAccounting;

class Program
{
    static void Main(string[] args)
    {
        var services = new ServiceCollection()
            .AddSingleton<IBankAccountRepository, InMemoryBankAccount>()
            .AddSingleton<ICategoryRepository, InMemoryCategory>()
            .AddSingleton<IOperationRepository, InMemoryOperation>()
            .AddSingleton<BankAccountFactory>().AddSingleton<CategoryFactory>().AddSingleton<OperationFactory>()
            .AddSingleton<BankAccountFacade>().AddSingleton<CategoryFacade>().AddSingleton<OperationFacade>()
            .AddSingleton<AnalyticsFacade>().AddSingleton<FinanceDataFacade>()
            .AddSingleton<DataImporter, CsvImporter>().AddSingleton<DataImporter, JsonImporter>()
            .AddTransient<FinanceMenu>();
        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<FinanceMenu>().Run();
    }
}

public class FinanceMenu
{
    private readonly BankAccountFacade _accounts;
    private readonly CategoryFacade _categories;
    private readonly OperationFacade _operations;
    private readonly AnalyticsFacade _analytics;
    private readonly FinanceDataFacade _data;
    private readonly IEnumerable<DataImporter> _formats;

    public FinanceMenu(BankAccountFacade accounts, CategoryFacade categories, OperationFacade operations,
        AnalyticsFacade analytics, FinanceDataFacade data, IEnumerable<DataImporter> formats)
    {
        _accounts = accounts; _categories = categories; _operations = operations;
        _analytics = analytics; _data = data; _formats = formats;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\nВШЭ-БАНК");
            Console.WriteLine("1. Создать счет  2. Удалить счет  3. Счета");
            Console.WriteLine("4. Создать категорию  5. Удалить категорию  6. Категории");
            Console.WriteLine("7. Создать операцию  8. Операции  9. Аналитика");
            Console.WriteLine("10. Экспорт  11. Редактировать счет  12. Редактировать категорию");
            Console.WriteLine("13. Редактировать операцию  14. Удалить операцию  15. Импорт");
            Console.WriteLine("16. Пересчитать балансы  0. Выход");
            Console.Write("Выбор: ");
            string? choice = Console.ReadLine();
            if (choice is null or "0") return;
            try
            {
                ICommand command = new ActionCommand(() => Execute(choice));
                new TimingCommandDecorator(command).Execute();
            }
            catch (OperationCanceledException) { return; }
            catch (Exception error) when (error is ArgumentException or FormatException or InvalidOperationException or
                IOException or UnauthorizedAccessException or OverflowException or System.Text.Json.JsonException or
                Microsoft.VisualBasic.FileIO.MalformedLineException)
            {
                Console.WriteLine($"Ошибка: {error.Message}");
            }
        }
    }

    private void Execute(string choice)
    {
        switch (choice)
        {
            case "1":
                new AccountCommand(_accounts, Read("Название"), Money("Начальный баланс")).Execute();
                Console.WriteLine("Счет создан.");
                break;
            case "2": _accounts.DeleteAccount(Id("ID счета")); Console.WriteLine("Счет удален."); break;
            case "3": foreach (var a in _accounts.GetAllAccounts()) Console.WriteLine($"[{a.Id}] {a.Name}: {a.Balance:F2} ₽"); break;
            case "4": _categories.CreateCategory(Read("Название"), Type()); Console.WriteLine("Категория создана."); break;
            case "5": _categories.DeleteCategory(Id("ID категории")); Console.WriteLine("Категория удалена."); break;
            case "6": foreach (var c in _categories.GetAllCategories()) Console.WriteLine($"[{c.Id}] {c.Name} ({c.Type})"); break;
            case "7": _operations.CreateOperation(Id("ID счета"), Id("ID категории"), Money("Сумма"), Read("Описание", true), Date("Дата (гггг-мм-дд)")); Console.WriteLine("Операция создана."); break;
            case "8": foreach (var op in _operations.GetAllOperations()) Console.WriteLine($"[{op.Id}] {op.Date:yyyy-MM-dd} | Счёт {op.BankAccountId} | Категория {op.CategoryId} | {op.SignedAmount:F2} ₽ | {op.Description}"); break;
            case "9":
                DateTime start = Date("Начальная дата");
                DateTime end = Date("Конечная дата");
                if (start > end) throw new FormatException("Начальная дата позже конечной.");
                _analytics.ShowAnalytics(start, end);
                break;
            case "10": Export(); break;
            case "11":
                _accounts.EditAccount(Id("ID счета"), Read("Новое название"), Money("Новый начальный баланс"));
                Console.WriteLine("Счет изменен.");
                break;
            case "12":
                _categories.EditCategory(Id("ID категории"), Read("Новое название"), Type());
                Console.WriteLine("Категория изменена.");
                break;
            case "13":
                _operations.EditOperation(Id("ID операции"), Id("ID счета"), Id("ID категории"), Money("Новая сумма"),
                    Read("Новое описание", true), Date("Дата (гггг-мм-дд)"));
                Console.WriteLine("Операция изменена.");
                break;
            case "14": _operations.DeleteOperation(Id("ID операции")); Console.WriteLine("Операция удалена."); break;
            case "15": Import(); break;
            case "16": _accounts.RecalculateBalances(); Console.WriteLine("Балансы пересчитаны."); break;
            default: Console.WriteLine("Неверный выбор."); break;
        }
    }

    private void Export()
    {
        string path = Read("Путь к CSV или JSON");
        if (File.Exists(path) && Read("Перезаписать? (да/нет)").ToLowerInvariant() != "да") return;
        DataImporter format = Format(path);
        string data = format.ExportData(_data.GetSnapshot());
        // Сохраняем даже пустой CSV как снимок с нулевым числом записей.
        File.WriteAllText(path, data);
        Console.WriteLine("Данные экспортированы.");
    }

    private void Import()
    {
        string path = Read("Путь к CSV или JSON");
        if (Read("Заменить текущие данные из файла? (да/нет)").ToLowerInvariant() != "да") return;
        Format(path).ImportData(File.ReadAllText(path), _data);
        Console.WriteLine("Данные импортированы.");
    }

    private DataImporter Format(string path) => _formats.FirstOrDefault(format =>
        format.Extension.Equals(Path.GetExtension(path), StringComparison.OrdinalIgnoreCase))
        ?? throw new FormatException("Поддерживаются только файлы .csv и .json.");

    private static string Read(string label, bool allowEmpty = false)
    {
        Console.Write(label + ": ");
        string value = Console.ReadLine()?.Trim() ?? throw new OperationCanceledException();
        if (!allowEmpty && value.Length == 0) throw new FormatException("Введите значение.");
        return value;
    }

    private static int Id(string label) => int.TryParse(Read(label), out int value) && value > 0
        ? value : throw new FormatException("Некорректный ID.");
    private static decimal Money(string label) => decimal.TryParse(Read(label).Replace(',', '.'), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
        CultureInfo.InvariantCulture, out decimal amount) ? amount : throw new FormatException("Некорректная сумма.");
    private static DateTime Date(string label) => DateTime.TryParseExact(Read(label), "yyyy-MM-dd",
        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date) ? date : throw new FormatException("Некорректная дата.");
    private static CategoryType Type() => Read("Тип (1 — доход, 2 — расход)") switch
    {
        "1" => CategoryType.Income, "2" => CategoryType.Expense, _ => throw new FormatException("Некорректный тип.")
    };
}
