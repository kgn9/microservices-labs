using ConfigLoader.Extensions;
using ConfigProvider;
using Products.Presentation.Grpc.Controllers;
using Products.Presentation.Grpc.Interceptors;

namespace Products.Presentation.Grpc.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGrpcPresentation(this IServiceCollection services)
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

    public static IServiceCollection AddConfigServer(this IServiceCollection services, IConfigurationBuilder builder)
    {
        var configProvider = new CustomConfigurationProvider();
        builder.AddCustomConfig(configProvider);
        services.AddSingleton(configProvider);

        IConfigurationRoot config = builder.Build();
        services.AddRefitLoader(config);
        services.AddConfigUpdater(config);

        return services;
    }
}
