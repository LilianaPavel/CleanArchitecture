using System.Collections.Generic;
using System.Linq;
using Application.Sales.Queries.GetAllSales;
using Application.Sales.Dto;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Moq;
using Xunit;

namespace UnitTests
{
    public class GetAllSalesQueryTests
    {
        [Fact]
        public void Execute_Maps_Sales_To_Dto()
        {
            // Arrange
            var mockRepo = new Mock<ISaleRepository>();
            var sales = new List<Sale>
            {
                new Sale { Id = 1, Product = new Product { Name = "P1", Price = 10 }, Customer = new Customer { Name = "C1" }, Employee = new Employee { Name = "E1" }, Date = System.DateTime.UtcNow },
                new Sale { Id = 2, Product = new Product { Name = "P2", Price = 20 }, Customer = new Customer { Name = "C2" }, Employee = new Employee { Name = "E2" }, Date = System.DateTime.UtcNow }
            };

            mockRepo.Setup(r => r.GetAll()).Returns(sales);

            var query = new GetAllSalesQuery(mockRepo.Object);

            // Act
            var result = query.Execute().ToList();

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal("P1", result[0].ProductName);
            Assert.Equal("C2", result[1].CustomerName);
        }
    }
}
