using System.Collections.Generic;
using Application.Customers.Dto;

namespace Application.Customers.Queries.GetAllCustomers
{
    public interface IGetAllCustomersQuery
    {
        IEnumerable<CustomerDto> Execute();
    }
}
