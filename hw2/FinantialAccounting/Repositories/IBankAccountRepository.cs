using FinantialAccounting.Domain;

namespace FinantialAccounting.Repositories;

public interface IBankAccountRepository
{
    void SaveAccount(BankAccount account);
    BankAccount? FindAccountById(int id);
    List<BankAccount> FindAllAccounts();
    void DeleteAccount(int id);
    void ReplaceAll(IEnumerable<BankAccount> items);
}
