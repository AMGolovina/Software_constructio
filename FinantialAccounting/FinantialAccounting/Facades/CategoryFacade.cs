using FinantialAccounting.Repositories;
using FinantialAccounting.Factories;
using FinantialAccounting.Domain;

namespace FinantialAccounting.Facades;

public class CategoryFacade
{
    private readonly ICategoryRepository _repo;
    private readonly CategoryFactory _factory;
    private int _nextId = 1;

    public CategoryFacade(ICategoryRepository repo, CategoryFactory factory)
    { _repo = repo; _factory = factory; }

    public Category CreateCategory(string name, CategoryType type)
    {
            var cat = _factory.CreateCategory(_nextId++, name, type);
            _repo.SaveCategory(cat);
            Console.WriteLine($"Категория '{name}' создана");
            return cat;
    }

    public IEnumerable<Category> GetAllCategories() => _repo.FindAllCategories();
    public Category GetCategory(int id) => _repo.FindCategoryById(id);
    public void DeleteCategory(int id) => _repo.DeleteCategory(id);
}