using FinantialAccounting.Domain;

namespace FinantialAccounting.Repositories;

public class InMemoryCategory : ICategoryRepository
{
    private readonly List<Category> _categories = new List<Category>();

    public void SaveCategory(Category category)
    {
        int index = _categories.FindIndex(item => item.Id == category.Id);
        if (index >= 0) _categories[index] = category;
        else _categories.Add(category);
    }

    public Category? FindCategoryById(int id)
    {
        return _categories.FirstOrDefault(c => c.Id == id);
    }

    public List<Category> FindAllCategories()
    {
        return _categories.ToList();
    }

    public void DeleteCategory(int id)
    {
        var category = FindCategoryById(id);
        if (category != null)
        {
            _categories.Remove(category);
        }
    }
    public void ReplaceAll(IEnumerable<Category> items)
    {
        var replacement = items.ToList();
        _categories.Clear();
        _categories.AddRange(replacement);
    }
}
