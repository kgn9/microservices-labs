using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Threading.Channels;

namespace Lab4.Kafka.Consumer;

public class KafkaConsumerBatchingHandler<TKey, TValue>
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOptions<BatchingOptions> _options;

    public KafkaConsumerBatchingHandler(IServiceScopeFactory scopeFactory, IOptions<BatchingOptions> options)
    {
        _scopeFactory = scopeFactory;
        _options = options;
    }

    public async Task HandleAsync(ChannelReader<Message<TKey, TValue>> reader, CancellationToken cancellationToken)
    {
        await Task.Yield();

        IAsyncEnumerable<IReadOnlyList<Message<TKey, TValue>>> messageChunks = reader
            .ReadAllAsync(cancellationToken)
            .ChunkAsync(_options.Value.BatchCount, _options.Value.Timeout);

        IKafkaConsumerHandler<TKey, TValue> handler = _scopeFactory
            .CreateScope().ServiceProvider
                .GetRequiredService<IKafkaConsumerHandler<TKey, TValue>>();

        await foreach (IReadOnlyList<Message<TKey, TValue>> chunk in messageChunks)
        {
            await handler.HandleAsync(chunk, cancellationToken);
        }
    }
}
