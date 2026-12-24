using FinantialAccounting.Repositories;
using FinantialAccounting.Factories;
using FinantialAccounting.Domain;

namespace FinantialAccounting.Facades;

public class OperationFacade
{
    private readonly IOperationRepository _repo;
    private readonly OperationFactory _factory;
    private readonly BankAccountFacade _accounts;
    private readonly CategoryFacade _categories;

    public OperationFacade(IOperationRepository repo, OperationFactory factory,
        BankAccountFacade accounts, CategoryFacade categories)
    {
        _repo = repo;
        _factory = factory;
        _accounts = accounts;
        _categories = categories;
    }

    public Operation CreateOperation(int accountId, int categoryId, decimal amount, string description, DateTime date)
    {
        int id = checked(_repo.FindAllOperations().Select(op => op.Id).DefaultIfEmpty(0).Max() + 1);
        var op = Build(id, accountId, categoryId, amount, description, date);
        _accounts.ApplyDeltas(new[] { (op.BankAccountId, op.SignedAmount) });
        _repo.SaveOperation(op);
        return op;
    }

    public Operation GetOperation(int id) => _repo.FindAllOperations().FirstOrDefault(op => op.Id == id)
        ?? throw new InvalidOperationException("Операция не найдена.");

    /// <summary>Отменяет эффект старой операции и применяет новую как одно изменение балансов.</summary>
    public void EditOperation(int id, int accountId, int categoryId, decimal amount, string description, DateTime date)
    {
        Operation previous = GetOperation(id);
        Operation replacement = Build(id, accountId, categoryId, amount, description, date);
        _accounts.ApplyDeltas(new[] { (previous.BankAccountId, -previous.SignedAmount), (replacement.BankAccountId, replacement.SignedAmount) });
        _repo.SaveOperation(replacement);
    }

    private Operation Build(int id, int accountId, int categoryId, decimal amount, string description, DateTime date)
    {
        _accounts.GetAccount(accountId);
        Category category = _categories.GetCategory(categoryId);
        return _factory.CreateOperation(id, accountId, categoryId, amount, description, date, category.Type);
    }

    public List<Operation> GetAllOperations() => _repo.FindAllOperations().OrderByDescending(op => op.Date).ToList();

    public List<Operation> GetOperationsByPeriod(DateTime start, DateTime end) =>
        _repo.FindOperationsByPeriod(start, end).OrderByDescending(op => op.Date).ToList();

    public void DeleteOperation(int id)
    {
        Operation op = GetOperation(id);
        _accounts.ApplyDeltas(new[] { (op.BankAccountId, -op.SignedAmount) });
        _repo.DeleteOperation(id);
    }
}
