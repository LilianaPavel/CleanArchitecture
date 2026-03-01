using Application.Interfaces.Repositories;
using Domain.Entities;
using System.Collections.Generic;
using System.Linq;

namespace Infrastructure.Repositories
{
    internal class ProductInMemoryRepository : IProductRepository
    {
        private readonly List<Product> _products = new List<Product>()
        {
            new Product { Id = 1, Name = "Laptop", Price = 1000 },
            new Product { Id = 2, Name = "Smartphone", Price = 500 },
            new Product { Id = 3, Name = "Tablet", Price = 300 },
            new Product { Id = 4, Name = "Headphones", Price = 150 },
            new Product { Id = 5, Name = "Smartwatch", Price = 200 },
        };

        public void Add(Product entity)
        {
            _products.Add(entity);
        }

        public void Delete(Product entity)
        {
            _products.Remove(entity);
        }

        public Product? Get(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public IEnumerable<Product> GetAll()
        {
            return _products.ToList();
        }
    }
}
