using System.Text;
using Microsoft.Extensions.DependencyInjection;

using FinantialAccounting.Domain;
using FinantialAccounting.Repositories;
using FinantialAccounting.Factories;
using FinantialAccounting.Facades;
using FinantialAccounting.Import;
using FinantialAccounting.Commands;

namespace FinantialAccounting;

class Program
{
    static void Main(string[] args)
    {
        var services = new ServiceCollection();

        // Repositories
        services.AddSingleton<IBankAccountRepository, InMemoryBankAccount>();
        services.AddSingleton<ICategoryRepository, InMemoryCategory>();
        services.AddSingleton<IOperationRepository, InMemoryOperation>();

        // Factories
        services.AddSingleton<BankAccountFactory>();
        services.AddSingleton<CategoryFactory>();
        services.AddSingleton<OperationFactory>();

        // Facades
        services.AddSingleton<BankAccountFacade>();
        services.AddSingleton<CategoryFacade>();
        services.AddSingleton<OperationFacade>();
        services.AddSingleton<AnalyticsFacade>();

        // Import
        services.AddSingleton<DataImporter, CsvImporter>();

        var provider = services.BuildServiceProvider();

        var accounts = provider.GetRequiredService<BankAccountFacade>();
        var categories = provider.GetRequiredService<CategoryFacade>();
        var operations = provider.GetRequiredService<OperationFacade>();
        var analytics = provider.GetRequiredService<AnalyticsFacade>();
        var importer = provider.GetRequiredService<DataImporter>();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("ВШЭ-БАНК\n");
            Console.WriteLine("1. Создать счет");
            Console.WriteLine("2. Удалить счет");
            Console.WriteLine("3. Показать счета");
            Console.WriteLine("4. Создать категорию");
            Console.WriteLine("5. Удалить категорию");
            Console.WriteLine("6. Показать категории");
            Console.WriteLine("7. Создать операцию");
            Console.WriteLine("8. Показать операции");
            Console.WriteLine("9. Аналитика");
            Console.WriteLine("10. Экспорт CSV");
            Console.WriteLine("0. Выход\n");
            Console.Write("Выбор: ");

            var choice = Console.ReadLine();
            if (choice == "0") break;

            Console.Clear();
            try
            {
                switch (choice)
                {
                    case "1": CreateAccountFlow(accounts); break;
                    case "2": DeleteAccountFlow(accounts); break;
                    case "3": ListAccountsFlow(accounts); break;
                    case "4": CreateCategoryFlow(categories); break;
                    case "5": DeleteCategoryFlow(categories); break;
                    case "6": ListCategoriesFlow(categories); break;
                    case "7": CreateOperationFlow(accounts, categories, operations); break;
                    case "8": ListOperationsFlow(operations); break;
                    case "9": analytics.ShowAnalytics(); break;
                    case "10": ExportCsvFlow(accounts, categories, operations); break;
                    default: Console.WriteLine("Неверный выбор"); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }

    private static void CreateAccountFlow(BankAccountFacade accounts)
    {
        Console.WriteLine("Создание счета\n");
        Console.Write("Название: ");
        var name = Console.ReadLine();
        Console.Write("Начальный баланс: ");
        if (!decimal.TryParse(Console.ReadLine(), out var balance))
        {
            Console.WriteLine("Некорректная сумма");
            return;
        }

        var cmd = new AccountCommand(accounts, name, balance);
        var timed = new TimingCommandDecorator(cmd);
        timed.Execute();
    }

    private static void DeleteAccountFlow(BankAccountFacade accounts)
    {
        Console.WriteLine("Удаление счета\n");
        Console.Write("ID счета: ");
        if (!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Некорректный ID");
            return;
        }

        accounts.DeleteAccount(id);
        Console.WriteLine("Готово");
    }

    private static void ListAccountsFlow(BankAccountFacade accounts)
    {
        Console.WriteLine("Счета\n");
        var accs = accounts.GetAllAccounts().ToList();
        if (!accs.Any())
        {
            Console.WriteLine("Нет счетов");
            return;
        }

        foreach (var a in accs) Console.WriteLine($"[{a.Id}] {a.Name} — {a.Balance:N2} руб.");
    }

    private static void CreateCategoryFlow(CategoryFacade categories)
    {
        Console.WriteLine("Создание категории\n");
        Console.Write("Название: ");
        var name = Console.ReadLine();
        Console.Write("Тип (1-Доход/2-Расход): ");
        var type = Console.ReadLine() == "1" ? CategoryType.Income : CategoryType.Expense;
        categories.CreateCategory(name, type);
    }

    private static void DeleteCategoryFlow(CategoryFacade categories)
    {
        Console.WriteLine("Удаление категории\n");
        Console.Write("ID категории: ");
        if (!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Некорректный ID");
            return;
        }

        categories.DeleteCategory(id);
        Console.WriteLine("Готово");
    }

    private static void ListCategoriesFlow(CategoryFacade categories)
    {
        Console.WriteLine("Категории\n");
        var cats = categories.GetAllCategories().ToList();
        if (!cats.Any())
        {
            Console.WriteLine("Нет категорий");
            return;
        }

        foreach (var c in cats)
            Console.WriteLine($"[{c.Id}] {c.Name} ({(c.Type == CategoryType.Income ? "Доход" : "Расход")})");
    }

    private static void CreateOperationFlow(BankAccountFacade accounts, CategoryFacade categories,
        OperationFacade operations)
    {
        Console.WriteLine("Создание операции\n");
        var accs = accounts.GetAllAccounts().ToList();
        var cats = categories.GetAllCategories().ToList();
        if (!accs.Any() || !cats.Any())
        {
            Console.WriteLine("Сначала создайте счет и категории");
            return;
        }

        Console.WriteLine("Счета:");
        foreach (var a in accs) Console.WriteLine($"[{a.Id}] {a.Name}");
        Console.Write("ID счета: ");
        if (!int.TryParse(Console.ReadLine(), out var accId))
        {
            Console.WriteLine("Некорректный ID");
            return;
        }

        Console.WriteLine("\nКатегории:");
        foreach (var c in cats)
            Console.WriteLine($"[{c.Id}] {c.Name} ({(c.Type == CategoryType.Income ? "Доход" : "Расход")})");
        Console.Write("ID категории: ");
        if (!int.TryParse(Console.ReadLine(), out var catId))
        {
            Console.WriteLine("Некорректный ID");
            return;
        }

        Console.Write("Сумма: ");
        if (!decimal.TryParse(Console.ReadLine(), out var amount))
        {
            Console.WriteLine("Некорректная сумма");
            return;
        }

        Console.Write("Описание: ");
        var desc = Console.ReadLine();

        operations.CreateOperation(accId, catId, amount, desc, DateTime.Today);
    }

    private static void ListOperationsFlow(OperationFacade operations)
    {
        Console.WriteLine("Операции\n");
        var ops = operations.GetAllOperations();
        if (!ops.Any())
        {
            Console.WriteLine("Операций нет");
            return;
        }

        foreach (var o in ops)
            Console.WriteLine(
                $"[{o.Id}] {o.Date:dd.MM.yyyy} | {o.Description} | {(o.Type == CategoryType.Income ? "+" : "-")}{o.Amount:N2} руб.");
    }

    private static void ExportCsvFlow(BankAccountFacade accounts, CategoryFacade categories, OperationFacade operations)
    {
        Console.WriteLine("Экспорт CSV\n");
        var sb = new StringBuilder();

        foreach (var a in accounts.GetAllAccounts())
            sb.AppendLine($"Счет,{a.Id},{a.Name},{a.Balance}");

        foreach (var c in categories.GetAllCategories())
            sb.AppendLine($"Категория,{c.Id},{c.Name},{c.Type}");

        foreach (var o in operations.GetAllOperations())
            sb.AppendLine(
                $"Операция,{o.Id},{o.BankAccountId},{o.CategoryId},{o.Amount},{o.Description},{o.Date:yyyy-MM-dd},{o.Type}");

        Console.WriteLine(sb.ToString());
    }
}