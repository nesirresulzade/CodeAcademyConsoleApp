

namespace ShopApp.Domain.Models
{
    public abstract class BaseEntity
    {
        protected BaseEntity(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }= DateTime.Now;
    }
}
