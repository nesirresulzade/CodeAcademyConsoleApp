

namespace ShopApp.Domain.Models
{
    public class Category : BaseEntity
    {
        private static int _counter;

        public Category(string name) : base(Interlocked.Increment(ref _counter))
        {
            Name = name;
        }

        public string Name { get; set; }
    }
}
