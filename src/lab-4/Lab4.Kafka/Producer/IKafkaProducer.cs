using Confluent.Kafka;

namespace Lab4.Kafka.Producer;

public interface IKafkaProducer<TKey, TValue>
{
        Task ProduceAsync(
            Message<TKey, TValue> kafkaMessage,
            CancellationToken cancellationToken);
}
