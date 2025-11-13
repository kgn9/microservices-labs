using Products.Presentation.Grpc.Controllers;
using Products.Presentation.Grpc.Interceptors;

namespace Products.Presentation.Grpc.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddGrpc(grpc => grpc.Interceptors.Add<OrderServerInterceptor>());

        return services;
    }

    public static IApplicationBuilder UsePresentation(this IApplicationBuilder builder)
    {
        builder.UseEndpoints(endpoints =>
        {
            endpoints.MapGrpcService<OrderController>();
            endpoints.MapGrpcService<ProductController>();
        });

        return builder;
    }
}
