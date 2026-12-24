using FinantialAccounting.Domain;

namespace FinantialAccounting.Repositories;

public class InMemoryOperation : IOperationRepository
{
    private readonly List<Operation> _operations = new List<Operation>();

    public void SaveOperation(Operation operation)
    {
        int index = _operations.FindIndex(item => item.Id == operation.Id);
        if (index >= 0) _operations[index] = operation;
        else _operations.Add(operation);
    }

    public List<Operation> FindOperationsByAccountId(int accountId)
    {
        return _operations.Where(op => op.BankAccountId == accountId).ToList();
    }

    public List<Operation> FindAllOperations()
    {
        return _operations.ToList();
    }

    public List<Operation> FindOperationsByPeriod(DateTime start, DateTime end)
    {
        return _operations.Where(op => op.Date >= start.Date && op.Date <= end.Date).ToList();
    }

    public void DeleteOperation(int id)
    {
        var op = _operations.FirstOrDefault(o => o.Id == id);
        if (op != null) _operations.Remove(op);
    }
    public void ReplaceAll(IEnumerable<Operation> items)
    {
        var replacement = items.ToList();
        _operations.Clear();
        _operations.AddRange(replacement);
    }
}
