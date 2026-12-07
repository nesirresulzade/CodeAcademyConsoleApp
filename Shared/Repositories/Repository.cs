

using ShopApp.Application.Interfaces.Repository;
using ShopApp.Domain.Models;

namespace ShopApp.Infrastructure.Repository
{
    public abstract class Repository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly List<T> _entities;

        protected Repository(List<T> entities)
        {
            _entities = entities;
        }

        protected bool Any(Func<T, bool> predicate) => _entities.Any(predicate);

        public void Add(T entity)
        {
            if (_entities.Contains(entity))
                throw new InvalidOperationException("Obyekt artıq siyahıdadır.");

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

        public T? GetById(int id)
        {
            return _entities.Find(entity => entity.Id == id);
        }

        public List<T> GetAll()
        {
            return new List<T>(_entities);
        }

        private T FindExisting(int id)
        {
            return GetById(id) ?? throw new KeyNotFoundException($"Id {id} ilə obyekt tapılmadı.");
        }
    }
}
