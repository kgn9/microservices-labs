using Confluent.Kafka;

namespace Lab4.Kafka.Consumer;

public interface IKafkaConsumerHandler<TKey, TValue>
{
    Task HandleAsync(IEnumerable<Message<TKey, TValue>> messages, CancellationToken cancellationToken);
}
