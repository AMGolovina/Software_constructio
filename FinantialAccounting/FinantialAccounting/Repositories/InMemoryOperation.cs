using FinantialAccounting.Domain;

namespace FinantialAccounting.Repositories;

public class InMemoryOperation : IOperationRepository
{
    private readonly List<Operation> _operations = new List<Operation>();

    public void SaveOperation(Operation operation)
    {
        _operations.Add(operation);
    }

    public List<Operation> FindOperationsByAccountId(int accountId)
    {
        return _operations.Where(op => op.BankAccountId == accountId).ToList();
    }

    public List<Operation> FindAllOperations()
    {
        return _operations;
    }

    public List<Operation> FindOperationsByPeriod(DateTime start, DateTime end)
    {
        return _operations.Where(op => op.Date >= start && op.Date <= end).ToList();
    }

    public void DeleteOperation(int id)
    {
        var op = _operations.FirstOrDefault(o => o.Id == id);
        if (op != null) _operations.Remove(op);
    }
}