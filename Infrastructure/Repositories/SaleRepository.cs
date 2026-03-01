using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Common;
using System.Collections.Generic;
using System.Linq;

namespace Infrastructure.Repositories
{
    internal class SaleRepository : ISaleRepository
    {
        private readonly IDatabaseContext _databaseContext;
        public SaleRepository(IDatabaseContext databaseContext)
        {
            _databaseContext = databaseContext;
        }

        public void Add(Sale entity)
        {
            _databaseContext.Sales.Add(entity);
        }

        public void Delete(Sale entity)
        {
            _databaseContext.Sales.Remove(entity);
        }

        public Sale? Get(int id)
        {
            return _databaseContext.Sales.FirstOrDefault(s => s.Id == id);
        }

        public IEnumerable<Sale> GetAll()
        {
            return _databaseContext.Sales.ToList();
        }
    }
}
