using FinantialAccounting.Domain;

namespace FinantialAccounting.Factories;

public class BankAccountFactory : EmptyFactory<BankAccount>
{
    public override BankAccount Create(params object[] args)
    {
        if (args.Length < 3)
            throw new ArgumentException("Недостаточно аргументов для создания счета");
            
        int id = Convert.ToInt32(args[0]);
        string name = args[1]?.ToString();
        decimal balance = Convert.ToDecimal(args[2]);
            
        return new BankAccount(id, name, balance);
    }
    
    public BankAccount CreateAccount(int id, string name, decimal balance)
        => Create(id, name, balance);
}