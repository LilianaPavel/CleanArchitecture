using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    internal class SaleInMemoryRepository : ISaleRepository
    {
        private readonly List<Sale> _sales = new List<Sale>();
      
        public void Add(Sale entity)
        {
            _sales.Add(entity);
        }

        public void Delete(Sale entity)
        {
            _sales.Remove(entity);
        }

        public Sale? Get(int id)
        {
            return _sales.FirstOrDefault(s => s.Id == id);
        }

        public IEnumerable<Sale> GetAll()
        {
            return _sales.ToList();
        }
    }
}
