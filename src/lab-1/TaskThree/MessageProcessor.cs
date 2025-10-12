using System.Threading.Channels;

namespace TaskThree;

public class MessageProcessor : IMessageProcessor, IMessageSender
{
    private readonly Channel<Message> _channel;
    private readonly IMessageHandler _messageHandler;

    public int BatchCount { get; set; } = 3;

    public TimeSpan Timeout { get; set; } = new TimeSpan(0, 1, 0);

    public MessageProcessor(IMessageHandler[] messageHandler)
    {
        _messageHandler = messageHandler[0];

        _channel = Channel.CreateUnbounded<Message>();
    }

    public void Complete()
    {
        _channel.Writer.Complete();
    }

    public async Task ProcessAsync(CancellationToken cancellationToken)
    {
        IAsyncEnumerable<IReadOnlyList<Message>> message_chunck = _channel.Reader
            .ReadAllAsync(cancellationToken)
            .ChunkAsync(BatchCount, Timeout);

        await foreach (IReadOnlyList<Message> messages in message_chunck)
        {
            await _messageHandler.HandleAsync(messages, cancellationToken);
        }
    }

    public async ValueTask SendAsync(Message message, CancellationToken cancellationToken)
    {
        await _channel.Writer.WriteAsync(message);
    }
}
