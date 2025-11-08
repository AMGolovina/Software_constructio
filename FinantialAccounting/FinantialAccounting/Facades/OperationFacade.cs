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
    private int _nextId = 1;

    public OperationFacade(
        IOperationRepository repo,
        OperationFactory factory,
        BankAccountFacade accounts,
        CategoryFacade categories)
    {
        _repo = repo;
        _factory = factory;
        _accounts = accounts;
        _categories = categories;
    }

    public Operation CreateOperation(int accountId, int categoryId, decimal amount, string description, DateTime date)
    {
        try
        {
            var acc = _accounts.GetAccount(accountId);
            var cat = _categories.GetCategory(categoryId);
            if (acc == null || cat == null)
            {
                Console.WriteLine("Счет или категория не найдены");
                return null;
            }

            var op = _factory.CreateOperation(_nextId++, accountId, categoryId, amount, description, date, cat.Type);

            bool isDeposit = (cat.Type == CategoryType.Income);
            _accounts.UpdateBalance(accountId, amount, isDeposit);

            _repo.SaveOperation(op);
            Console.WriteLine($"Операция '{description}' создана");
            return op;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка создания операции: {ex.Message}");
            return null;
        }
    }

    public List<Operation> GetAllOperations()
    {
        return _repo.FindAllOperations()
            .OrderByDescending(o => o.Date)
            .ToList();
    }

    public List<Operation> GetOperationsByPeriod(DateTime start, DateTime end)
    {
        return _repo.FindOperationsByPeriod(start, end)
            .OrderByDescending(o => o.Date)
            .ToList();
    }

    public void DeleteOperation(int id)
    {
        var op = _repo.FindAllOperations().FirstOrDefault(o => o.Id == id);
        if (op == null) return;

        bool isDeposit = (op.Type == CategoryType.Expense);
        _accounts.UpdateBalance(op.BankAccountId, op.Amount, isDeposit);

        _repo.DeleteOperation(id);
        Console.WriteLine("Операция удалена");
    }
}