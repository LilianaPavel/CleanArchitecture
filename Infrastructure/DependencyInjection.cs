using Application.Interfaces.Repositories;
using Infrastructure.Common;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            // Register infrastructure layer services here
            services.AddSingleton<ISaleRepository, SaleInMemoryRepository>();
            services.AddSingleton<ICustomerRepository, CustomerInMemoryRepository>();
            services.AddSingleton<IEmployeeRepository, EmployeeInMemoryRepository>();
            services.AddSingleton<IProductRepository, ProductInMemoryRepository>();
            // Use a lightweight in-memory unit of work for this demo
            services.AddSingleton<IUnityOfWork, InMemoryUnityOfWork>();
    
            return services;
        }
    }
}
