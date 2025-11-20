using Confluent.Kafka;

namespace Lab4.Kafka.Consumer;

public class ConsumerOptions
{
    public string BootstrapServers { get; set; } = string.Empty;

    public string GroupId { get; set; } = string.Empty;

    public string GroupInstanceId { get; set; } = string.Empty;

    public AutoOffsetReset AutoOffsetReset { get; set; } = AutoOffsetReset.Earliest;

    public bool EnableAutoCommit { get; set; } = false;

    public string Topic { get; set; } = string.Empty;
}
