using FinantialAccounting.Domain;

namespace FinantialAccounting.Facades;

public class AnalyticsFacade
{
    private readonly BankAccountFacade _accounts;
    private readonly CategoryFacade _categories;
    private readonly OperationFacade _operations;

    public AnalyticsFacade(BankAccountFacade accounts, CategoryFacade categories, OperationFacade operations)
    { _accounts = accounts; _categories = categories; _operations = operations; }

    public void ShowAnalytics()
    {
        Console.WriteLine("\nФИНАНСОВАЯ АНАЛИТИКА\n");
        var accs = _accounts.GetAllAccounts();
        var ops = _operations.GetAllOperations();

        var total = accs.Sum(a => a.Balance);
        var income = ops.Where(o => o.Type == CategoryType.Income).Sum(o => o.Amount);
        var expense = ops.Where(o => o.Type == CategoryType.Expense).Sum(o => o.Amount);

        Console.WriteLine($"Общий баланс: {total:N2} ₽");
        Console.WriteLine($"Доходы: {income:N2} ₽");
        Console.WriteLine($"Расходы: {expense:N2} ₽");

        Console.WriteLine("\nРасходы по категориям");
        var groups = ops.Where(o => o.Type == CategoryType.Expense)
            .GroupBy(o => o.CategoryId)
            .Select(g => new { g.Key, Sum = g.Sum(x => x.Amount) })
            .OrderByDescending(x => x.Sum);
        foreach (var g in groups)
        {
            var cat = _categories.GetCategory(g.Key);
            var pct = expense > 0 ? (g.Sum / expense) * 100 : 0;
            Console.WriteLine($"{cat?.Name}: {g.Sum:N2} ₽ ({pct:F1}%)");
        }
    }
}