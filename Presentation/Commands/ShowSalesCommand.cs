using System.Collections.Generic;
using Application.Sales.Queries.GetAllSales;
using Application.Sales.Dto;

namespace Presentation.Commands
{
    public class ShowSalesCommand
    {
        private readonly IGetAllSalesQuery _query;

        public ShowSalesCommand(IGetAllSalesQuery query)
        {
            _query = query;
        }

        public void Execute()
        {
            var sales = _query.Execute();

            foreach (var sale in sales)
            {
                Console.WriteLine($"Sale #{sale.Id}: {sale.ProductName} sold to {sale.CustomerName} by {sale.EmployeeName} (Price: {sale.ProductPrice:C})");
            }
        }
    }
}
