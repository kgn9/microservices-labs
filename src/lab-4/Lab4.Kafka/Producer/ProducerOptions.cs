namespace Lab4.Kafka.Producer;

public class ProducerOptions
{
    public string BootstrapServers { get; set; } = string.Empty;

    public string TopicName { get; set; } = string.Empty;
}
