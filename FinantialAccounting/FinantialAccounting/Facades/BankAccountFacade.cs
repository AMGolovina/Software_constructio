using FinantialAccounting.Factories;
using FinantialAccounting.Repositories;
using FinantialAccounting.Domain;

namespace FinantialAccounting.Facades;

public class BankAccountFacade
{
    private readonly IBankAccountRepository _repo;
    private readonly BankAccountFactory _factory;
    private int _nextId = 1;
    
    public BankAccountFacade(IBankAccountRepository repo, BankAccountFactory factory)
    {
        _repo = repo;
        _factory = factory;
    }

    public BankAccount CreateAccount(string name, decimal balance)
    {
        var acc = _factory.CreateAccount(_nextId++, name, balance);
        _repo.SaveAccount(acc);
        Console.WriteLine($"Счет '{name}' создан");
        return acc;
    }

    public IEnumerable<BankAccount> GetAllAccounts() => _repo.FindAllAccounts();
    public BankAccount GetAccount(int id) => _repo.FindAccountById(id);
    public void DeleteAccount(int id) => _repo.DeleteAccount(id);

    public void UpdateBalance(int id, decimal amount, bool isDeposit)
    {
        var acc = _repo.FindAccountById(id);
        if (acc == null) return;

        var delta = isDeposit ? amount : -amount;
        var newBalance = acc.Balance + delta;
        if (newBalance < 0)
        {
            Console.WriteLine("Недостаточно средств");
            return;
        }
        acc.Balance = newBalance;
        _repo.SaveAccount(acc);
    }
}