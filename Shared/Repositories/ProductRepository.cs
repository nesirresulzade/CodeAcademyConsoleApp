

using ShopApp.Application.Interfaces.Repository;
using ShopApp.Domain.Models;
using ShopApp.Infrastructure.Data;

namespace ShopApp.Infrastructure.Repository
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context.Products)
        {
        }

        public bool HasProductsInCategory(int categoryId)
        {
            return Any(product => product.Category.Id == categoryId);
        }

        protected override void CopyChanges(Product source, Product target)
        {
            target.Name = source.Name;
            target.Count = source.Count;
            target.Price = source.Price;
            target.Category = source.Category;
        }
    }
}
