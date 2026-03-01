using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Application.Sales.Commands.CreateSale
{
    public class CreateSaleCommand : ICreateSaleCommand
    {
        private readonly ISaleRepository _saleRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IProductRepository _productRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IUnityOfWork _unityOfWork;

        public CreateSaleCommand(
            ISaleRepository saleRepository, 
            ICustomerRepository customerRepository, 
            IProductRepository productRepository, 
            IEmployeeRepository employeeRepository,
            IUnityOfWork unityOfWork)
        {
            _saleRepository = saleRepository;
            _customerRepository = customerRepository;
            _productRepository = productRepository;
            _employeeRepository = employeeRepository;
            _unityOfWork = unityOfWork;
        }

        public void Execute(CreateSaleModel model)
        {
            var customer = _customerRepository.Get(model.CustomerId);
            var product = _productRepository.Get(model.ProductId);
            var employee = _employeeRepository.Get(model.EmployeeId);

            _saleRepository.Add(new Sale
            {
                Customer = customer,
                Product = product,
                Employee = employee,
                Date = DateTime.Now
            });

            _unityOfWork.Save();
        }
    }
}
