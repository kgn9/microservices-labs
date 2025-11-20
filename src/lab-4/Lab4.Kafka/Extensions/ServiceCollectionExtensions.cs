using Lab4.Kafka.Producer;
using Microsoft.Extensions.DependencyInjection;

namespace Lab4.Kafka.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddProducer<TKey, TValue>(this IServiceCollection services)
    {
        services.AddSingleton<IKafkaProducer<TKey, TValue>, KafkaProducer<TKey, TValue>>();

        return services;
    }
}
