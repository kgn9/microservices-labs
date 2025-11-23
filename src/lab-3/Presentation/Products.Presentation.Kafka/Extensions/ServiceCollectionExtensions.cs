using Lab4.Kafka.Consumer;
using Lab4.Kafka.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Orders.Kafka.Contracts;
using Products.Presentation.Kafka.Consumer;
using Products.Presentation.Kafka.Producer;

namespace Products.Presentation.Kafka.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddKafkaPresentation(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IKafkaConsumerHandler<OrderProcessingKey, OrderProcessingValue>,
            OrderProcessingConsumerHandler>();
        services.AddScoped<IOrderCreationProducerHandler, OrderCreationProducerHandler>();

        services.AddProducer<OrderCreationKey, OrderCreationValue>(configuration);
        services.AddConsumerReader<OrderProcessingKey, OrderProcessingValue>(configuration);

        return services;
    }
}