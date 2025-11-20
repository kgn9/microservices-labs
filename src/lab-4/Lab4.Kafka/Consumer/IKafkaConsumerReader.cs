using Confluent.Kafka;
using System.Threading.Channels;

namespace Lab4.Kafka.Consumer;

public interface IKafkaConsumerReader<TKey, TValue>
{
    Task ReadAsync(
        ChannelWriter<Message<TKey, TValue>> writer,
        CancellationToken cancellationToken);
}
