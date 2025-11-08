using FinantialAccounting.Domain;

namespace FinantialAccounting.Factories;

public class OperationFactory : EmptyFactory<Operation>
{
    
    public override Operation Create(params object[] args)
    {
        if (args.Length < 7)
            throw new ArgumentException("Недостаточно аргументов для создания операции");
            
        int id = Convert.ToInt32(args[0]);
        CategoryType type = (CategoryType)args[6];
        int bankAccountId = Convert.ToInt32(args[1]);
        decimal amount = Convert.ToDecimal(args[3]);
        DateTime date = (DateTime)args[5];
        string description = args[4]?.ToString();
        int categoryId = Convert.ToInt32(args[2]);
            
        return new Operation(id, type, bankAccountId, amount, date, description, categoryId);
    }
    
    public Operation CreateOperation(int id, int accountId, int categoryId, decimal amount, 
        string description, DateTime date, CategoryType type) 
        => Create(id, accountId, categoryId, amount, description, date, type);
}