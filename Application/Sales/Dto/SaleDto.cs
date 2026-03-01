using System;

namespace Application.Sales.Dto
{
    public class SaleDto
    {
        public int Id { get; set; }
        public string? ProductName { get; set; }
        public double? ProductPrice { get; set; }
        public string? CustomerName { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime Date { get; set; }
    }
}
