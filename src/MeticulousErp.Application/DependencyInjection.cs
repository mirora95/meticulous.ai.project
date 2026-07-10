using MeticulousErp.Application.Interfaces;
using MeticulousErp.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MeticulousErp.Application;

/// <summary>Registration helpers for the application service layer.</summary>
public static class DependencyInjection
{
    /// <summary>Registers the application use-case services.</summary>
    /// <param name="services">The service collection to add registrations to.</param>
    /// <returns>The same <paramref name="services"/> instance for chaining.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IDashboardService, DashboardService>();
        return services;
    }
}
