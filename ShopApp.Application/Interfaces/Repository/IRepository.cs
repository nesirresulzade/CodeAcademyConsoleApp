using ShopApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApp.Application.Interfaces.Repository
{
    public interface IRepository<T> where T : BaseEntity
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        T? GetbyId(int id);
        List<T> GetAll();
    }
}
