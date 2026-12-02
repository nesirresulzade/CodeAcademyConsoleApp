
using ShopApp.Domain.Models;
namespace ShopApp.Infrastructure.Data
{
    public class AppDbContext
    {
        internal List<Category> Categories { get; } = new();
        internal List<Product> Products { get; } = new();
    }
}
