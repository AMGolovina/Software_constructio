using FinantialAccounting.Domain;

namespace FinantialAccounting.Factories;

public class CategoryFactory : EmptyFactory<Category>
{

    public override Category Create(params object[] args)
    {
        if (args.Length < 3)
            throw new ArgumentException("Недостаточно аргументов для создания категории");

        int id = Convert.ToInt32(args[0]);
        CategoryType type = (CategoryType)args[2];
        string name = args[1]?.ToString() ?? "";

        return new Category(id, type, name);
    }

    public Category CreateCategory(int id, string name, CategoryType type)
        => Create(id, name, type);
}
