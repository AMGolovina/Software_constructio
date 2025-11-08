namespace FinantialAccounting.Domain;

public class BankAccount
{
    public int Id { get; set; }
    public string Name  { get; set; }
    public decimal Balance  { get; set; }

    public BankAccount(int id, string name, decimal balance)
    {
        if (string.IsNullOrEmpty(name))
        {
            Console.WriteLine("Название не может быть пустым");
        }

        if (balance < 0)
        {
            Console.WriteLine("Баланс не может быть отрицательным");
        }
        Id = id;
        Name = name;
        Balance = balance;
    }
}