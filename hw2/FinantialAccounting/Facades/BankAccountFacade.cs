using FinantialAccounting.Factories;
using FinantialAccounting.Repositories;
using FinantialAccounting.Domain;

namespace FinantialAccounting.Facades;

public class BankAccountFacade
{
    private readonly IBankAccountRepository _repo;
    private readonly BankAccountFactory _factory;
    private readonly IOperationRepository _operations;

    public BankAccountFacade(IBankAccountRepository repo, BankAccountFactory factory, IOperationRepository operations)
    {
        _repo = repo;
        _factory = factory;
        _operations = operations;
    }

    public BankAccount CreateAccount(string name, decimal balance)
    {
        int id = checked(_repo.FindAllAccounts().Select(account => account.Id).DefaultIfEmpty(0).Max() + 1);
        var acc = _factory.CreateAccount(id, name, balance);
        _repo.SaveAccount(acc);
        return acc;
    }

    public IEnumerable<BankAccount> GetAllAccounts() => _repo.FindAllAccounts();
    public BankAccount GetAccount(int id) => _repo.FindAccountById(id) ?? throw new InvalidOperationException("Счет не найден.");

    public void EditAccount(int id, string name, decimal openingBalance)
    {
        var account = GetAccount(id);
        decimal newBalance = account.Balance + (openingBalance - account.OpeningBalance);
        account.Update(name, openingBalance, newBalance);
        _repo.SaveAccount(account);
    }

    public void DeleteAccount(int id)
    {
        GetAccount(id);
        if (_operations.FindOperationsByAccountId(id).Count > 0)
            throw new InvalidOperationException("Счет связан с операциями. Сначала удалите или перенесите их.");
        _repo.DeleteAccount(id);
    }

    /// <summary>Сначала проверяет все новые балансы, затем применяет изменения.</summary>
    public void ApplyDeltas(IEnumerable<(int AccountId, decimal Amount)> deltas)
    {
        var changes = deltas.GroupBy(delta => delta.AccountId).Select(group =>
        {
            BankAccount account = GetAccount(group.Key);
            return (Account: account, Balance: account.Balance + group.Sum(delta => delta.Amount));
        }).ToList();
        if (changes.Any(item => item.Balance < 0)) throw new InvalidOperationException("Недостаточно средств.");
        foreach (var item in changes)
        {
            item.Account.SetBalance(item.Balance);
            _repo.SaveAccount(item.Account);
        }
    }

    /// <summary>Пересчитывает баланс по исходному остатку и всем связанным операциям.</summary>
    public void RecalculateBalances()
    {
        var changes = _repo.FindAllAccounts().Select(account =>
            (Account: account, Balance: account.OpeningBalance + _operations.FindOperationsByAccountId(account.Id).Sum(op => op.SignedAmount))).ToList();
        if (changes.Any(item => item.Balance < 0)) throw new InvalidOperationException("Пересчет приводит к отрицательному балансу.");
        foreach (var change in changes)
        {
            change.Account.SetBalance(change.Balance);
            _repo.SaveAccount(change.Account);
        }
    }
}
