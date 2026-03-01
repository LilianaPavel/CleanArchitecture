using System.Collections.Generic;
using System.Linq;
using Application.Customers.Dto;
using Application.Interfaces.Repositories;

namespace Application.Customers.Queries.GetAllCustomers
{
    public class GetAllCustomersQuery : IGetAllCustomersQuery
    {
        private readonly ICustomerRepository _customerRepository;

        public GetAllCustomersQuery(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public IEnumerable<CustomerDto> Execute()
        {
            return _customerRepository.GetAll().Select(c => new CustomerDto { Id = c.Id, Name = c.Name });
        }
    }
}
