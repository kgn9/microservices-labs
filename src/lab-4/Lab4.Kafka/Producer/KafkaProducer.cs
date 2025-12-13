using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Lab4.Kafka.Producer;

public class KafkaProducer<TKey, TValue> : IKafkaProducer<TKey, TValue>
{
    private readonly IProducer<TKey, TValue> _producer;
    private readonly ILogger _logger;
    private readonly IOptions<ProducerOptions> _options;

    public KafkaProducer(
        IOptions<ProducerOptions> options,
        ILogger logger,
        ISerializer<TKey> keySerializer,
        ISerializer<TValue> valueSerializer)
    {
        _logger = logger;
        _options = options;

        ProducerOptions producerOptions = _options.Value;

        var config = new ProducerConfig()
        {
            BootstrapServers = producerOptions.BootstrapServers,
        };

        _producer = new ProducerBuilder<TKey, TValue>(config)
            .SetKeySerializer(keySerializer)
            .SetValueSerializer(valueSerializer)
            .Build();
    }

    public async Task ProduceAsync(
        Message<TKey, TValue> kafkaMessage,
        CancellationToken cancellationToken)
    {
        string topicName = _options.Value.TopicName;

        try
        {
            await _producer.ProduceAsync(
                topicName,
                kafkaMessage,
                cancellationToken);
        }
        catch (Exception e)
        {
            _logger.LogError($"Error producing in topic {topicName}: {e.Message}");
        }
    }
}
