using FinantialAccounting.Repositories;
using FinantialAccounting.Factories;
using FinantialAccounting.Domain;

namespace FinantialAccounting.Facades;

public class CategoryFacade
{
    private readonly ICategoryRepository _repo;
    private readonly CategoryFactory _factory;
    private readonly IOperationRepository _operations;

    public CategoryFacade(ICategoryRepository repo, CategoryFactory factory, IOperationRepository operations)
    {
        _repo = repo;
        _factory = factory;
        _operations = operations;
    }

    public Category CreateCategory(string name, CategoryType type)
    {
        int id = checked(_repo.FindAllCategories().Select(category => category.Id).DefaultIfEmpty(0).Max() + 1);
        var cat = _factory.CreateCategory(id, name, type);
        _repo.SaveCategory(cat);
        return cat;
    }

    public IEnumerable<Category> GetAllCategories() => _repo.FindAllCategories();
    public Category GetCategory(int id) => _repo.FindCategoryById(id) ?? throw new InvalidOperationException("Категория не найдена.");

    public void EditCategory(int id, string name, CategoryType type)
    {
        Category previous = GetCategory(id);
        if (previous.Type != type && _operations.FindAllOperations().Any(op => op.CategoryId == id))
            throw new InvalidOperationException("Нельзя менять тип категории, пока с ней связаны операции.");
        _repo.SaveCategory(_factory.CreateCategory(id, name, type));
    }

    public void DeleteCategory(int id)
    {
        GetCategory(id);
        if (_operations.FindAllOperations().Any(op => op.CategoryId == id))
            throw new InvalidOperationException("Сначала удалите или перенесите операции этой категории.");
        _repo.DeleteCategory(id);
    }
}
