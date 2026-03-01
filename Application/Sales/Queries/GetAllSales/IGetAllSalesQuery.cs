using System.Collections.Generic;
using Application.Sales.Dto;

namespace Application.Sales.Queries.GetAllSales
{
    public interface IGetAllSalesQuery
    {
        IEnumerable<SaleDto> Execute();
    }
}
