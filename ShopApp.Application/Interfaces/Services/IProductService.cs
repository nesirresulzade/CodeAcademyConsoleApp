using ShopApp.Domain.Models;

namespace ShopApp.Application.Interfaces.Services;

public interface IProductService
{
    string ValidateName(string name, int? currentId = null);
    Product CreateProduct(string name, int count, decimal price, int categoryId);
    Product GetProductById(int id);
    void DeleteProductById(int id);
    void UpdateProduct(int id, string name, int count, decimal price, int categoryId);
    List<Product> GetAllProducts();
    List<Product> SortProductsByPrice(bool descending = false);
    List<Product> SearchProductsByName(string text);
    List<Product> FilterProductsByCategoryName(string categoryName);
}
