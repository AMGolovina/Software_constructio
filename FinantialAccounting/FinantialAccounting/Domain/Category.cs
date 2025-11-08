namespace FinantialAccounting.Domain;

public class Category
{
    public int Id { get; set; }
    public CategoryType Type { get; set; }
    public string Name { get; set; }

    public Category(int id, CategoryType type, string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            Console.WriteLine("Название не может быть пустым");
        }
        
        Id = id;
        Type = type;
        Name = name;
    }
}