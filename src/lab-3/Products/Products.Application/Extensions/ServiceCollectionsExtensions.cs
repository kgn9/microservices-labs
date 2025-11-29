using Microsoft.Extensions.DependencyInjection;
using Products.Application.Services;
using Products.Contracts;

namespace Products.Application.Extensions;

public static class ServiceCollectionsExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderService, OrderService>();

        return services;
    }
}
