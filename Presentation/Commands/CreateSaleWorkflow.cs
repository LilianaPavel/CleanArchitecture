using Application.Sales.Commands.CreateSale;
using Application.Customers.Queries.GetAllCustomers;
using Application.Products.Queries.GetAllProducts;
using Application.Employees.Queries.GetAllEmployees;

namespace Presentation.Commands
{
    public class CreateSaleWorkflow
    {
        private readonly IGetAllCustomersQuery _customersQuery;
        private readonly IGetAllProductsQuery _productsQuery;
        private readonly IGetAllEmployeesQuery _employeesQuery;
        private readonly ICreateSaleCommand _createSaleCommand;

        public CreateSaleWorkflow(
            IGetAllCustomersQuery customersQuery,
            IGetAllProductsQuery productsQuery,
            IGetAllEmployeesQuery employeesQuery,
            ICreateSaleCommand createSaleCommand)
        {
            _customersQuery = customersQuery;
            _productsQuery = productsQuery;
            _employeesQuery = employeesQuery;
            _createSaleCommand = createSaleCommand;
        }

        public void Run()
        {
            Console.Write("Do you want to create a new sale? (y/N): ");
            var answer = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(answer) && answer.Trim().ToLowerInvariant() == "y")
            {
                Console.WriteLine("Customers:");
                foreach (var c in _customersQuery.Execute()) Console.WriteLine($"{c.Id}: {c.Name}");

                Console.Write("Choose customer id: ");
                var customerId = ReadIntFromConsole();

                Console.WriteLine("Products:");
                foreach (var p in _productsQuery.Execute()) Console.WriteLine($"{p.Id}: {p.Name} ({p.Price})");

                Console.Write("Choose product id: ");
                var productId = ReadIntFromConsole();

                Console.WriteLine("Employees:");
                foreach (var e in _employeesQuery.Execute()) Console.WriteLine($"{e.Id}: {e.Name}");

                Console.Write("Choose employee id: ");
                var employeeId = ReadIntFromConsole();

                var model = new CreateSaleModel { CustomerId = customerId, ProductId = productId, EmployeeId = employeeId };
                _createSaleCommand.Execute(model);

                Console.WriteLine("Sale created.");
            }
        }

        private int ReadIntFromConsole()
        {
            while (true)
            {
                var input = Console.ReadLine();
                if (int.TryParse(input, out var value)) return value;
                Console.Write("Invalid number. Try again: ");
            }
        }
    }
}
