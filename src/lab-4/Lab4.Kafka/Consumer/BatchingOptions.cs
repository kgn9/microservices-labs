namespace Lab4.Kafka.Consumer;

public class BatchingOptions
{
    public int BatchSize { get; set; }

    public int BatchCount { get; set; }

    public TimeSpan Timeout { get; set; }
}
