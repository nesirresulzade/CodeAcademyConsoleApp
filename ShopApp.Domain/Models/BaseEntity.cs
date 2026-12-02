namespace ShopApp.Domain.Models
{
    public abstract class BaseEntity
    {
        private static int _counter = 0;
        protected BaseEntity()
        {
            Id = ++_counter;
        }

        public int Id { get; private set; }
        public DateTime CreatedDate { get; set; }= DateTime.Now;
    }
}
