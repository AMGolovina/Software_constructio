using FinantialAccounting.Domain;

namespace FinantialAccounting.Export;

/// <summary>Посетитель формирует единый снимок всех объектов для экспорта в разные форматы.</summary>
public class SnapshotVisitor : IFinanceVisitor
{
    public FinanceSnapshot Snapshot { get; } = new();
    public void Visit(BankAccount account) =>
        Snapshot.Accounts.Add(new(account.Id, account.Name, account.OpeningBalance, account.Balance));
    public void Visit(Category category) =>
        Snapshot.Categories.Add(new(category.Id, category.Type, category.Name));
    public void Visit(Operation operation) =>
        Snapshot.Operations.Add(new(operation.Id, operation.Type, operation.BankAccountId, operation.Amount,
            operation.Date, operation.Description, operation.CategoryId));
}
