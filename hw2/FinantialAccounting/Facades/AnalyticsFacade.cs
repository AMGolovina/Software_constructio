using FinantialAccounting.Domain;

namespace FinantialAccounting.Facades;

public class AnalyticsFacade
{
    private readonly BankAccountFacade _accounts;
    private readonly CategoryFacade _categories;
    private readonly OperationFacade _operations;

    public AnalyticsFacade(BankAccountFacade accounts, CategoryFacade categories, OperationFacade operations)
    {
        _accounts = accounts; _categories = categories; _operations = operations;
    }

    public void ShowAnalytics(DateTime start, DateTime end)
    {
        var ops = _operations.GetOperationsByPeriod(start, end);
        decimal income = ops.Where(op => op.Type == CategoryType.Income).Sum(op => op.Amount);
        decimal expense = ops.Where(op => op.Type == CategoryType.Expense).Sum(op => op.Amount);
        Console.WriteLine($"Общий баланс: {_accounts.GetAllAccounts().Sum(a => a.Balance):N2} ₽");
        Console.WriteLine($"Доходы за период: {income:N2} ₽");
        Console.WriteLine($"Расходы за период: {expense:N2} ₽");
        Console.WriteLine($"Разница: {income - expense:N2} ₽");
        foreach (var group in ops.GroupBy(op => op.CategoryId).OrderByDescending(g => g.Sum(op => op.Amount)))
        {
            Category category = _categories.GetCategory(group.Key);
            Console.WriteLine($"{category.Name} ({category.Type}): {group.Sum(op => op.Amount):N2} ₽");
        }
    }
}
