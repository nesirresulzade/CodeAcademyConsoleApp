using ShopApp.Domain.Models;

namespace ShopApp.Application.Interfaces.Repository
{
    public interface IProductRepository : IRepository<Product>
    {
        bool HasProductsInCategory(int categoryId);
    }
}
