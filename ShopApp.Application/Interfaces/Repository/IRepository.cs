using ShopApp.Domain.Models;

namespace ShopApp.Application.Interfaces.Repository
{
    public interface IRepository<T> where T : BaseEntity
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        T? GetById(int id);
        List<T> GetAll();
    }
}
