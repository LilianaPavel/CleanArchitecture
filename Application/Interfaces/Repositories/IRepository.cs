
using System.Collections.Generic;

namespace Application.Interfaces.Repositories
{
    public interface IRepository<T>
    {
        T? Get(int id);
        IEnumerable<T> GetAll();
        void Add(T entity);
        void Delete(T entity);
    }
}
