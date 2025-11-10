using HttpGateway.Controllers;

namespace HttpGateway.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddControllers(this IServiceCollection services)
    {
        services.AddScoped<OrderController>();

        return services;
    }
}
