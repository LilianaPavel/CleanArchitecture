using Domain.Entities;
using System.Data.Entity;

namespace Infrastructure.Common
{
    internal class DatabaseContext : DbContext, IDatabaseContext
    {
        public IDbSet<Customer> Customers { get; set; }
        public IDbSet<Employee> Employees { get; set; }
        public IDbSet<Product> Products { get; set; }   
        public IDbSet<Sale> Sales { get; set; } 

        public void Save()
        {
            this.SaveChanges();
        }
    }
}
