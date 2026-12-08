namespace ShopApp.Domain.Models
{
    public abstract class BaseEntity
    {
        protected BaseEntity(int id)
        {
            Id = id;
        }

        public int Id { get; }
        public DateTime CreatedDate { get; } = DateTime.Now;
    }
}
