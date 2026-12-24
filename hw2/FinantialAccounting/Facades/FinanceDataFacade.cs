using FinantialAccounting.Domain;
using FinantialAccounting.Export;
using FinantialAccounting.Factories;
using FinantialAccounting.Repositories;

namespace FinantialAccounting.Facades;

/// <summary>Формирует снимок и применяет импорт только после проверки всех связанных объектов.</summary>
public class FinanceDataFacade
{
    private readonly IBankAccountRepository _accounts;
    private readonly ICategoryRepository _categories;
    private readonly IOperationRepository _operations;
    private readonly BankAccountFactory _accountFactory;
    private readonly CategoryFactory _categoryFactory;
    private readonly OperationFactory _operationFactory;

    public FinanceDataFacade(IBankAccountRepository accounts, ICategoryRepository categories,
        IOperationRepository operations, BankAccountFactory accountFactory, CategoryFactory categoryFactory,
        OperationFactory operationFactory)
    {
        _accounts = accounts; _categories = categories; _operations = operations;
        _accountFactory = accountFactory; _categoryFactory = categoryFactory; _operationFactory = operationFactory;
    }

    public FinanceSnapshot GetSnapshot()
    {
        var visitor = new SnapshotVisitor();
        foreach (var account in _accounts.FindAllAccounts()) account.Accept(visitor);
        foreach (var category in _categories.FindAllCategories()) category.Accept(visitor);
        foreach (var operation in _operations.FindAllOperations()) operation.Accept(visitor);
        return visitor.Snapshot;
    }

    public void Replace(FinanceSnapshot snapshot)
    {
        if (snapshot.Accounts == null || snapshot.Categories == null || snapshot.Operations == null ||
            snapshot.Accounts.Any(row => row == null) || snapshot.Categories.Any(row => row == null) ||
            snapshot.Operations.Any(row => row == null))
            throw new FormatException("Снимок должен содержать три коллекции данных.");

        var accounts = snapshot.Accounts.Select(row => _accountFactory.CreateAccount(row.Id, row.Name, row.OpeningBalance)).ToList();
        var categories = snapshot.Categories.Select(row => _categoryFactory.CreateCategory(row.Id, row.Name, row.Type)).ToList();
        var accountsById = accounts.ToDictionary(account => account.Id);
        var categoriesById = categories.ToDictionary(category => category.Id);
        var operations = snapshot.Operations.Select(row =>
        {
            if (!accountsById.ContainsKey(row.BankAccountId) ||
                !categoriesById.TryGetValue(row.CategoryId, out Category? category) || category.Type != row.Type)
                throw new FormatException("Операция ссылается на отсутствующий счет или несовместимую категорию.");
            return _operationFactory.CreateOperation(row.Id, row.BankAccountId, row.CategoryId, row.Amount,
                row.Description, row.Date, row.Type);
        }).ToList();
        if (operations.Select(op => op.Id).Distinct().Count() != operations.Count)
            throw new FormatException("Повторяющиеся ID операций.");

        var deltas = operations.GroupBy(op => op.BankAccountId).ToDictionary(group => group.Key, group => group.Sum(op => op.SignedAmount));
        foreach (BankAccount account in accounts)
            account.SetBalance(account.OpeningBalance + deltas.GetValueOrDefault(account.Id));

        _accounts.ReplaceAll(accounts);
        _categories.ReplaceAll(categories);
        _operations.ReplaceAll(operations);
    }
}
