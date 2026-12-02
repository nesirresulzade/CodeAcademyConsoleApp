

namespace ShopApp.Domain.Models
{
    public class Category : BaseEntity
    {
        public Category(string name)
        {
            Name = name;
        }

        public string Name { get; set; }
    }
}
