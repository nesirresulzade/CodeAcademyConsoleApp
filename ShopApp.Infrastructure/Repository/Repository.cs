

using ShopApp.Application.Interfaces.Repository;
using ShopApp.Domain.Models;
using ShopApp.Infrastructure.Data;

namespace ShopApp.Infrastructure.Repository
{
    public abstract class Repository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly AppDbContext _context;
        private readonly List<T> _entities;

        protected Repository(AppDbContext context, List<T> entities)
        {
            _context = context;
            _entities = entities;
        }

        public void Add(T entity)
        {
            if (_entities.Contains(entity))
                throw new InvalidOperationException("Obyekt artıq siyahıdadır.");

            entity.Id = _context.NextId();
            _entities.Add(entity);
        }

        public void Update(T entity)
        {
            var existing = FindExisting(entity.Id);
            CopyChanges(entity, existing);
        }

        protected abstract void CopyChanges(T source, T target);

        public void Delete(T entity)
        {
            _entities.Remove(FindExisting(entity.Id));
        }

        public T? GetbyId(int id)
        {
            return _entities.Find(entity => entity.Id == id);
        }

        public List<T> GetAll()
        {
            return new List<T>(_entities);
        }

        private T FindExisting(int id)
        {
            return GetbyId(id) ?? throw new KeyNotFoundException($"Id {id} ilə obyekt tapılmadı.");
        }
    }
}
