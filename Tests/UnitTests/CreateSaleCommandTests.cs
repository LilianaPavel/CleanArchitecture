using System;
using Application.Sales.Commands.CreateSale;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Moq;
using Xunit;

namespace UnitTests
{
    public class CreateSaleCommandTests
    {
        [Fact]
        public void Execute_Adds_New_Sale_And_Saves()
        {
            // Arrange
            var saleRepo = new Mock<ISaleRepository>();
            var customerRepo = new Mock<ICustomerRepository>();
            var productRepo = new Mock<IProductRepository>();
            var employeeRepo = new Mock<IEmployeeRepository>();
            var uow = new Mock<IUnityOfWork>();

            var customer = new Customer { Id = 1, Name = "Cust" };
            var product = new Product { Id = 2, Name = "Prod", Price = 100 };
            var employee = new Employee { Id = 3, Name = "Emp" };

            customerRepo.Setup(r => r.Get(1)).Returns(customer);
            productRepo.Setup(r => r.Get(2)).Returns(product);
            employeeRepo.Setup(r => r.Get(3)).Returns(employee);

            Sale? added = null;
            saleRepo.Setup(r => r.Add(It.IsAny<Sale>())).Callback<Sale>(s => added = s);

            var command = new CreateSaleCommand(saleRepo.Object, customerRepo.Object, productRepo.Object, employeeRepo.Object, uow.Object);

            var model = new CreateSaleModel { CustomerId = 1, ProductId = 2, EmployeeId = 3 };

            // Act
            command.Execute(model);

            // Assert
            Assert.NotNull(added);
            Assert.Equal(customer, added.Customer);
            Assert.Equal(product, added.Product);
            Assert.Equal(employee, added.Employee);
            Assert.True((DateTime.UtcNow - added.Date).TotalSeconds < 5);
            uow.Verify(w => w.Save(), Times.Once);
        }
    }
}
