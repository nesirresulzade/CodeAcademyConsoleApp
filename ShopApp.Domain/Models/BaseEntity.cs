namespace ShopApp.Domain.Models
{
    public abstract class BaseEntity
    {
        private static int _counter = 0;
        protected BaseEntity(string name)
        {
            Id = ++_counter;
            Name = name;
        }

        public int Id { get; private set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }= DateTime.Now;
    }
}
