using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Products.Presentation.Grpc.Controllers;

namespace Products.Presentation.Grpc.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddControllers(this IServiceCollection services)
    {
        services.AddGrpc();

        return services;
    }

    public static IApplicationBuilder UseControllers(this IApplicationBuilder builder)
    {
        builder.UseEndpoints(endpoints =>
            endpoints.MapGrpcService<OrderController>());

        return builder;
    }
}
