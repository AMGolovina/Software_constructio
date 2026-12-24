namespace FinantialAccounting.Domain;

public class Operation
{
    public int Id { get; }
    public CategoryType Type { get; }
    public int BankAccountId { get; }
    public decimal Amount { get; }
    public DateTime Date { get; }
    public string Description { get; }
    public int CategoryId { get; }

    public Operation(int id, CategoryType type, int bankAccountId, decimal amount, DateTime date,
        string description, int categoryId)
    {
        if (id <= 0 || bankAccountId <= 0 || categoryId <= 0 || !Enum.IsDefined(type))
            throw new ArgumentException("Некорректные идентификаторы или тип операции.");
        if (amount <= 0) throw new ArgumentException("Сумма операции должна быть больше нуля.");
        if (date == default) throw new ArgumentException("Укажите дату операции.");
        Id = id;
        Type = type;
        BankAccountId = bankAccountId;
        Amount = amount;
        Date = date.Date;
        Description = description ?? "";
        CategoryId = categoryId;
    }

    public decimal SignedAmount => Type == CategoryType.Income ? Amount : -Amount;

    public void Accept(IFinanceVisitor visitor) => visitor.Visit(this);
}
