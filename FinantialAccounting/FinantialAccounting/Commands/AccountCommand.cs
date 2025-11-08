using FinantialAccounting.Facades;
using FinantialAccounting.Domain;

namespace FinantialAccounting.Commands;

public class AccountCommand : ICommand
{
    private readonly BankAccountFacade _facade;
    private readonly string _name;
    private readonly decimal _balance;
    private BankAccount _created;

    public AccountCommand(BankAccountFacade facade, string name, decimal balance)
    {
        _facade = facade;
        _name = name;
        _balance = balance;
    }

    public void Execute() => _created = _facade.CreateAccount(_name, _balance);
}