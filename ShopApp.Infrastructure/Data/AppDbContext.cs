
using ShopApp.Domain.Models;
namespace ShopApp.Infrastructure.Data
{
    public class AppDbContext
    {
        private int _lastId;

        public List<Category> Categories { get; } = new();
        public List<Product> Products { get; } = new();

        internal int NextId()
        {
            return checked(++_lastId);
        }
    }
}
