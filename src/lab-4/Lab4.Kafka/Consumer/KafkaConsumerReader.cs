using Confluent.Kafka;
using Microsoft.Extensions.Options;
using System.Threading.Channels;

namespace Lab4.Kafka.Consumer;

public class KafkaConsumerReader<TKey, TValue>
{
    private readonly IOptionsSnapshot<ConsumerOptions> _options;
    private readonly IDeserializer<TKey> _keyDeserializer;
    private readonly IDeserializer<TValue> _valueDeserializer;

    public KafkaConsumerReader(
        IOptionsSnapshot<ConsumerOptions> options,
        IDeserializer<TKey> keyDeserializer,
        IDeserializer<TValue> valueDeserializer)
    {
        _options = options;
        _keyDeserializer = keyDeserializer;
        _valueDeserializer = valueDeserializer;
    }

    public async Task ReadAsync(ChannelWriter<Message<TKey, TValue>> writer, CancellationToken cancellationToken)
    {
        await Task.Yield();

        ConsumerOptions consumerOptions = _options.Value;

        var config = new ConsumerConfig
        {
            BootstrapServers = consumerOptions.BootstrapServers,
            GroupId = consumerOptions.GroupId,
            GroupInstanceId = consumerOptions.GroupInstanceId,
            AutoOffsetReset = consumerOptions.AutoOffsetReset,
            EnableAutoCommit = consumerOptions.EnableAutoCommit,
        };

        using IConsumer<TKey, TValue> consumer = new ConsumerBuilder<TKey, TValue>(config)
            .SetKeyDeserializer(_keyDeserializer)
            .SetValueDeserializer(_valueDeserializer)
            .Build();

        consumer.Subscribe(consumerOptions.Topic);

        try
        {
            while (cancellationToken.IsCancellationRequested is false)
            {
                ConsumeResult<TKey, TValue> result = consumer.Consume(cancellationToken);
                await writer.WriteAsync(result.Message, cancellationToken);
            }
        }
        finally
        {
            consumer.Close();
        }
    }
}
