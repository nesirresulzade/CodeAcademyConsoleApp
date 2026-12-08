

namespace ShopApp.Domain.Models
{
    public class Product : BaseEntity
    {
        private static int _counter;

        public Product(string name, int count, decimal price, Category category)
            : base(Interlocked.Increment(ref _counter))
        {
            Name = name;
            Count = count;
            Price = price;
            Category = category;
        }

        public string Name { get; set; }
        public int Count { get; set; }
        public decimal Price { get; set; }
        public Category Category { get; set; }

    }
}
