using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Threading.Channels;

namespace Lab4.Kafka.Consumer;

public class KafkaConsumerBackgroundService<TKey, TValue> : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger _logger;
    private readonly IOptions<BatchingOptions> _options;

    public KafkaConsumerBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILoggerFactory loggerFactory,
        IOptions<BatchingOptions> options)
    {
        _scopeFactory = scopeFactory;
        _logger = loggerFactory.CreateLogger<KafkaConsumerBackgroundService<TKey, TValue>>();
        _options = options;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await RestartUntilStoppedAsync(stoppingToken);
    }

    private async Task RestartUntilStoppedAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await StartConsumer(cancellationToken);
            }
            catch (Exception e) when (e is not OperationCanceledException or TaskCanceledException)
            {
                _logger.LogError($"Message consumer failed: {e}");
            }
        }
    }

    private async Task StartConsumer(CancellationToken cancellationToken)
    {
        var channel = Channel.CreateBounded<Message<TKey, TValue>>(_options.Value.BatchCount);

        KafkaConsumerReader<TKey, TValue> reader = _scopeFactory
            .CreateScope().ServiceProvider
                .GetRequiredService<KafkaConsumerReader<TKey, TValue>>();

        KafkaConsumerBatchingHandler<TKey, TValue> handler = new(_scopeFactory, _options);

        await Task.WhenAll(
            reader.ReadAsync(channel.Writer, cancellationToken),
            handler.HandleAsync(channel.Reader, cancellationToken));
    }
}
