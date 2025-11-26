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
        services.AddScoped<IKafkaProducer<TKey, TValue>, KafkaProducer<TKey, TValue>>();

        return services;
    }

    public static IServiceCollection AddConsumerReader<TKey, TValue>(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ConsumerOptions>(configuration);
        services.Configure<BatchingOptions>(configuration);

        services.AddTransient<KafkaConsumerReader<TKey, TValue>>();

        return services;
    }

    public static IServiceCollection AddProtobufSerialization<TProducerKey, TProducerValue, TConsumerKey, TConsumerValue>(this IServiceCollection services)
        where TProducerKey : IMessage<TProducerKey>, new()
        where TProducerValue : IMessage<TProducerValue>, new()
        where TConsumerKey : IMessage<TConsumerKey>, new()
        where TConsumerValue : IMessage<TConsumerValue>, new()
    {
        services.AddSingleton<ISerializer<TProducerKey>, ProtobufSerializer<TProducerKey>>();
        services.AddSingleton<ISerializer<TProducerValue>, ProtobufSerializer<TProducerValue>>();

        services.AddSingleton<IDeserializer<TConsumerKey>, ProtobufSerializer<TConsumerKey>>();
        services.AddSingleton<IDeserializer<TConsumerValue>, ProtobufSerializer<TConsumerValue>>();

        return services;
    }
}
