using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Threading.Channels;

namespace Lab4.Kafka.Consumer;

public class KafkaConsumerBackgroundService<TKey, TValue> : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger _logger;
    private readonly IOptions<BatchingOptions> _options;

    public KafkaConsumerBackgroundService(
        IServiceProvider serviceProvider,
        ILogger logger,
        IOptions<BatchingOptions> options)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _options = options;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await RestartUntilStoppedAsync(stoppingToken);
    }

    private async Task RestartUntilStoppedAsync(CancellationToken cancellationToken)
    {
        while (cancellationToken.IsCancellationRequested is false)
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
        var channel = Channel.CreateBounded<Message<TKey, TValue>>(_options.Value.BatchSize);

        IKafkaConsumerReader<TKey, TValue> reader = _serviceProvider
            .GetRequiredService<IKafkaConsumerReader<TKey, TValue>>();

        KafkaConsumerBatchingHandler<TKey, TValue> handler = new(_serviceProvider, _options);

        await Task.WhenAll(
            reader.ReadAsync(channel.Writer, cancellationToken),
            handler.HandleAsync(channel.Reader, cancellationToken));
    }
}
