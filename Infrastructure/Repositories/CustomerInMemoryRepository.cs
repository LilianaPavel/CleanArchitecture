using Application.Interfaces.Repositories;
using Domain.Entities;
using System.Collections.Generic;
using System.Linq;

namespace Infrastructure.Repositories
{
    internal class CustomerInMemoryRepository : ICustomerRepository
    {
        private readonly List<Customer> _customers = new List<Customer>()
        {
            new Customer { Id = 1, Name = "John Doe" },
            new Customer { Id = 2, Name = "Alice Johnson" },
            new Customer { Id = 3, Name = "Charlie Davis" },
            new Customer { Id = 4, Name = "David Lee" },
            new Customer { Id = 5, Name = "Emily Clark" },
        };

        public void Add(Customer entity)
        {
            _customers.Add(entity);
        }

        public void Delete(Customer entity)
        {
            _customers.Remove(entity);
        }

        public Customer? Get(int id)
        {
            return _customers.FirstOrDefault(c => c.Id == id);
        }

        public IEnumerable<Customer> GetAll()
        {
            return _customers.ToList();
        }
    }
}
