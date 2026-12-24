using FinantialAccounting.Domain;

namespace FinantialAccounting.Repositories;

public interface ICategoryRepository
{
    void SaveCategory(Category category);
    Category? FindCategoryById(int id);
    List<Category> FindAllCategories();
    public void DeleteCategory(int id);
    void ReplaceAll(IEnumerable<Category> items);
}
