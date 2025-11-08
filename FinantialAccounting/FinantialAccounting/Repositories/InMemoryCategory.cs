using FinantialAccounting.Domain;

namespace FinantialAccounting.Repositories;

public class InMemoryCategory : ICategoryRepository
{
    private readonly List<Category> _categories = new List<Category>();

    public void SaveCategory(Category category)
    {
        _categories.Add(category);
    }

    public Category FindCategoryById(int id)
    {
        return _categories.FirstOrDefault(c => c.Id == id);
    }

    public List<Category> FindAllCategories()
    {
        return _categories;
    }

    public void DeleteCategory(int id)
    {
        var category = FindCategoryById(id);
        if (category != null)
        {
            _categories.Remove(category);
        }
    }
}