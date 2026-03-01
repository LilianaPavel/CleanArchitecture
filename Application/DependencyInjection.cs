using Application.Sales.Queries.GetAllSales;
using Application.Sales.Commands.CreateSale;
using Application.Customers.Queries.GetAllCustomers;
using Application.Products.Queries.GetAllProducts;
using Application.Employees.Queries.GetAllEmployees;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddTransient<IGetAllSalesQuery, GetAllSalesQuery>();
            services.AddTransient<ICreateSaleCommand, CreateSaleCommand>();
            // Register newly added application queries
            services.AddTransient<IGetAllCustomersQuery, GetAllCustomersQuery>();
            services.AddTransient<IGetAllProductsQuery, GetAllProductsQuery>();
            services.AddTransient<IGetAllEmployeesQuery, GetAllEmployeesQuery>();

            return services;
        }
    }
}
