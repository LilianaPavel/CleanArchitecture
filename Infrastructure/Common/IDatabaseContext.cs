using Domain.Entities;
using System.Data.Entity;

namespace Infrastructure.Common
{
    internal interface IDatabaseContext
    {
        IDbSet<Customer> Customers { get; set; }
        IDbSet<Employee> Employees { get; set; }
        IDbSet<Product> Products { get; set; }
        IDbSet<Sale> Sales { get; set; }

        void Save();
    }
}
