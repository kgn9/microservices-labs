using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Lab4.Kafka.Producer;

public class KafkaProducer<TKey, TValue> : IKafkaProducer<TKey, TValue>
{
    private readonly IProducer<TKey, TValue> _producer;
    private readonly ILogger _logger;
    private readonly IOptions<ProducerOptions> _options;

    public KafkaProducer(IOptions<ProducerOptions> options, ILogger logger)
    {
        _logger = logger;
        _options = options;

        ProducerOptions producerOptions = _options.Value;

        var config = new ProducerConfig()
        {
            BootstrapServers = producerOptions.BootstrapServers,
        };

        _producer = new ProducerBuilder<TKey, TValue>(config)
            .Build();
    }

    public async Task ProduceAsync(
        IAsyncEnumerable<Message<TKey, TValue>> kafkaMessages,
        CancellationToken cancellationToken)
    {
        string topicName = _options.Value.TopicName;

        try
        {
            await foreach (Message<TKey, TValue> message in kafkaMessages)
            {
                await _producer.ProduceAsync(
                    topicName,
                    message,
                    cancellationToken);
            }
        }
        catch (Exception e)
        {
            _logger.LogError($"Error producing in topic {topicName}: {e.Message}");
        }
    }
}
