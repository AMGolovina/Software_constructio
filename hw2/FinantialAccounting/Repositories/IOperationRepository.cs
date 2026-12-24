using FinantialAccounting.Domain;

namespace FinantialAccounting.Repositories;

public interface IOperationRepository
{
    void SaveOperation(Operation operation);
    List<Operation> FindOperationsByAccountId(int id);
    List<Operation> FindAllOperations();
    List<Operation> FindOperationsByPeriod(DateTime start, DateTime end);
    void DeleteOperation(int id);
    void ReplaceAll(IEnumerable<Operation> items);
}
