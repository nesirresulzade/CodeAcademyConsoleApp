

namespace ShopApp.Domain.Models
{
    public class Product : BaseEntity
    {
        public Product(int id, string name, int count, decimal price, Category category) : base(id, name)
        {
            Count = count;
            Price = price;
            Category = category;
        }

        public int Count { get; set; }
        public decimal Price { get; set; }
        public Category Category { get; set; }

    }
}
