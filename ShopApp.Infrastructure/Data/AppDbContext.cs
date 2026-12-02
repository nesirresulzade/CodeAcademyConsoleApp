
using ShopApp.Domain.Models;
namespace ShopApp.Infrastructure.Data
{
    public class AppDbContext
    {
        public List<Category> Categories { get; } = new();
        public List<Product> Products { get; } = new();
    }
}
