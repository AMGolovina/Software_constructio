using FinantialAccounting.Domain;

namespace FinantialAccounting.Repositories;

public class InMemoryBankAccount : IBankAccountRepository
{
    private readonly List<BankAccount> _bankAccounts = new List<BankAccount>();

    public void SaveAccount(BankAccount bankAccount)
    {
        var idx = _bankAccounts.FindIndex(a => a.Id == bankAccount.Id);
        if (idx >= 0) _bankAccounts[idx] = bankAccount;
        else _bankAccounts.Add(bankAccount);
    }

    public BankAccount? FindAccountById(int id)
    {
        return _bankAccounts.FirstOrDefault(a => a.Id.Equals(id));
    }

    public List<BankAccount> FindAllAccounts()
    {
        return _bankAccounts.ToList();
    }

    public void DeleteAccount(int id)
    {
        var account = FindAccountById(id);
        if (account != null)
        {
            _bankAccounts.Remove(account);
        }
    }
    public void ReplaceAll(IEnumerable<BankAccount> items)
    {
        var replacement = items.ToList();
        _bankAccounts.Clear();
        _bankAccounts.AddRange(replacement);
    }
}
