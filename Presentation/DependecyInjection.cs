using Microsoft.Extensions.DependencyInjection;

namespace Presentation
{
    public static class DependecyInjection
    {
        public static IServiceCollection AddPresentation(this IServiceCollection services)
        {
            services.AddTransient<Commands.ShowSalesCommand>();
            services.AddTransient<Commands.CreateSaleWorkflow>();
            return services;
        }
    }
}
