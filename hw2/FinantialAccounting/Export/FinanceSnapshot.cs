using FinantialAccounting.Domain;
using System.Text.Json.Serialization;

namespace FinantialAccounting.Export;

public class FinanceSnapshot
{
    public sealed record AccountRow(int Id, string Name, decimal OpeningBalance, decimal Balance);
    public sealed record CategoryRow(int Id, CategoryType Type, string Name);
    public sealed record OperationRow(int Id, CategoryType Type, int BankAccountId, decimal Amount,
        DateTime Date, string Description, int CategoryId);

    [JsonRequired]
    public List<AccountRow> Accounts { get; set; } = new();
    [JsonRequired]
    public List<CategoryRow> Categories { get; set; } = new();
    [JsonRequired]
    public List<OperationRow> Operations { get; set; } = new();
}
