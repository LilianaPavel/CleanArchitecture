using Application.Interfaces.Repositories;
using Domain.Entities;
using System.Collections.Generic;
using System.Linq;

namespace Infrastructure.Repositories
{
    internal class EmployeeInMemoryRepository : IEmployeeRepository
    {
        private readonly List<Employee> _employees = new List<Employee>()
        {
            new Employee { Id = 1, Name = "Jane Smith" },
            new Employee { Id = 2, Name = "Bob Brown" },
            new Employee { Id = 3, Name = "Eve Wilson" },
            new Employee { Id = 4, Name = "Frank Miller" },
            new Employee { Id = 5, Name = "Grace Taylor" },
        };

        public void Add(Employee entity)
        {
            _employees.Add(entity);
        }

        public void Delete(Employee entity)
        {
            _employees.Remove(entity);
        }

        public Employee? Get(int id)
        {
            return _employees.FirstOrDefault(e => e.Id == id);
        }

        public IEnumerable<Employee> GetAll()
        {
            return _employees.ToList();
        }
    }
}
