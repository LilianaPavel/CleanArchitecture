using System.Collections.Generic;
using System.Linq;
using Application.Interfaces.Repositories;
using Application.Sales.Dto;
using Domain.Entities;

namespace Application.Sales.Queries.GetAllSales
{
    public class GetAllSalesQuery : IGetAllSalesQuery
    {
        private readonly ISaleRepository _saleRepository;

        public GetAllSalesQuery(ISaleRepository saleRepository)
        {
            _saleRepository = saleRepository;
        }

        public IEnumerable<SaleDto> Execute()
        {
            return _saleRepository.GetAll().Select(s => new SaleDto
            {
                Id = s.Id,
                ProductName = s.Product?.Name,
                ProductPrice = s.Product?.Price,
                CustomerName = s.Customer?.Name,
                EmployeeName = s.Employee?.Name,
                Date = s.Date
            });
        }
    }
}
