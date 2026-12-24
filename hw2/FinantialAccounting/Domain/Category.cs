namespace FinantialAccounting.Domain;

public class Category
{
    public int Id { get; }
    public CategoryType Type { get; }
    public string Name { get; }

    public Category(int id, CategoryType type, string name)
    {
        if (id <= 0 || !Enum.IsDefined(type)) throw new ArgumentException("Некорректный ID или тип категории.");
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Название категории не может быть пустым.");
        Id = id;
        Type = type;
        Name = name.Trim();
    }

    public void Accept(IFinanceVisitor visitor) => visitor.Visit(this);
}
