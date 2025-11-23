using Confluent.Kafka;
using Google.Protobuf;
using Lab4.Kafka.Consumer;
using Lab4.Kafka.Producer;
using Lab4.Kafka.Serializers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Lab4.Kafka.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddProducer<TKey, TValue>(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ProducerOptions>(configuration);
        services.AddSingleton<IKafkaProducer<TKey, TValue>, KafkaProducer<TKey, TValue>>();

        return services;
    }

    public static IServiceCollection AddConsumerReader<TKey, TValue>(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ConsumerOptions>(configuration);
        services.AddTransient<KafkaConsumerReader<TKey, TValue>>();

        return services;
    }

    public static IServiceCollection AddProtobufSerialization<TKey, TValue>(this IServiceCollection services)
        where TKey : IMessage<TKey>, new()
        where TValue : IMessage<TValue>, new()
    {
        services.AddSingleton<ISerializer<TKey>, ProtobufSerializer<TKey>>();
        services.AddSingleton<ISerializer<TValue>, ProtobufSerializer<TValue>>();

        services.AddSingleton<IDeserializer<TKey>, ProtobufSerializer<TKey>>();
        services.AddSingleton<IDeserializer<TValue>, ProtobufSerializer<TValue>>();

        return services;
    }
}
