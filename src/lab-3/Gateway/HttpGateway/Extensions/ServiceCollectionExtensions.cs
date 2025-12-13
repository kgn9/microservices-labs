using ConfigLoader.Extensions;
using ConfigProvider;
using Grpc.Clients.Order;
using Grpc.Clients.Product;
using HttpGateway.Clients;
using HttpGateway.Middlewares;
using HttpGateway.Models.Configuration;
using Microsoft.Extensions.Options;
using Orders.ProcessingService.Contracts;

namespace HttpGateway.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGrpcClients(this IServiceCollection services)
    {
        services.AddGrpcClient<OrderCreationService.OrderCreationServiceClient>((provider, conf) =>
        {
            IOptions<GrpcClientConfig> options = provider.GetRequiredService<IOptions<GrpcClientConfig>>();
            conf.Address = new Uri(options.Value.Address);
        });
        services.AddGrpcClient<ProductService.ProductServiceClient>((provider, conf) =>
        {
            IOptions<GrpcClientConfig> options = provider.GetRequiredService<IOptions<GrpcClientConfig>>();
            conf.Address = new Uri(options.Value.Address);
        });
        services.AddGrpcClient<OrderService.OrderServiceClient>((provider, conf) =>
        {
            IOptions<GrpcClientConfig> options = provider.GetRequiredService<IOptions<GrpcClientConfig>>();
            conf.Address = new Uri(options.Value.ProcessingServiceAddress);
        });

        services.AddScoped<OrderClient>();
        services.AddScoped<ProductClient>();
        services.AddScoped<OrderProcessingClient>();

        services.AddScoped<GrpcExceptionToHttpCodeMiddleware>();

        return services;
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
