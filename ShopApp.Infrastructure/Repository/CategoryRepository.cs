

using ShopApp.Application.Interfaces.Repository;
using ShopApp.Domain.Models;
using ShopApp.Infrastructure.Data;

namespace ShopApp.Infrastructure.Repository
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context, context.Categories)
        {
        }

        protected override void CopyChanges(Category source, Category target)
        {
            target.Name = source.Name;
        }
    }
}
