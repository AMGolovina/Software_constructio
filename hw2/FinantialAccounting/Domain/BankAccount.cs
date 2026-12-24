namespace FinantialAccounting.Domain;

public class BankAccount
{
    public int Id { get; }
    public string Name { get; private set; }
    public decimal OpeningBalance { get; private set; }
    public decimal Balance { get; private set; }

    public BankAccount(int id, string name, decimal balance)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Название счета не может быть пустым.");
        if (balance < 0) throw new ArgumentException("Баланс не может быть отрицательным.");
        Id = id;
        Name = name.Trim();
        OpeningBalance = balance;
        Balance = balance;
    }

    internal void Update(string name, decimal openingBalance, decimal newBalance)
    {
        if (string.IsNullOrWhiteSpace(name) || openingBalance < 0 || newBalance < 0)
            throw new ArgumentException("Некорректное название или баланс.");
        Name = name.Trim();
        OpeningBalance = openingBalance;
        Balance = newBalance;
    }

    internal void SetBalance(decimal balance)
    {
        if (balance < 0) throw new InvalidOperationException("Недостаточно средств.");
        Balance = balance;
    }

    public void Accept(IFinanceVisitor visitor) => visitor.Visit(this);
}
