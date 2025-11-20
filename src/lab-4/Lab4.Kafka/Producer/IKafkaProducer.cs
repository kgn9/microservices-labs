using Confluent.Kafka;

namespace Lab4.Kafka.Producer;

public interface IKafkaProducer<TKey, TValue>
{
        Task ProduceAsync(
            IAsyncEnumerable<Message<TKey, TValue>> kafkaMessages,
            CancellationToken cancellationToken);
}
