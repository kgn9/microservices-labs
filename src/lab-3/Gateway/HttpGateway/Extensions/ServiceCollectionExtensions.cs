using Grpc.Clients.Order;
using Grpc.Clients.Product;
using HttpGateway.Clients;
using HttpGateway.Models.Configuration;
using Microsoft.Extensions.Options;

namespace HttpGateway.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGrpcClients(this IServiceCollection services)
    {
        services.AddGrpcClient<OrderService.OrderServiceClient>((provider, conf) =>
        {
            IOptions<GrpcClientConfig> options = provider.GetRequiredService<IOptions<GrpcClientConfig>>();
            conf.Address = new Uri("http://localhost:5140");
        });
        services.AddGrpcClient<ProductService.ProductServiceClient>((provider, conf) =>
        {
            IOptions<GrpcClientConfig> options = provider.GetRequiredService<IOptions<GrpcClientConfig>>();
            conf.Address = new Uri(options.Value.Address);
        });

        services.AddScoped<OrderClient>();

        return services;
    }
}
