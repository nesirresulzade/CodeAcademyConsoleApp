using ShopApp.Domain.Models;

namespace ShopApp.Application.Interfaces.Services;

public interface ICategoryService
{
    string ValidateName(string name, int? currentId = null);
    Category CreateCategory(string name);
    Category GetCategoryById(int id);
    void UpdateCategory(int id, string name);
    void DeleteCategoryById(int id);
    List<Category> GetAllCategories();
    List<Category> SortCategoriesByName(bool descending = false);
    List<Category> SearchCategoriesByName(string text);
}
