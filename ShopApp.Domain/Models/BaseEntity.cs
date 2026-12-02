namespace ShopApp.Domain.Models
{
    public abstract class BaseEntity
    {
        private static int _counter;
        protected BaseEntity()
        {
            Id = Interlocked.Increment(ref _counter);
        }

        public int Id { get; }
        public DateTime CreatedDate { get; } = DateTime.Now;
    }
}
