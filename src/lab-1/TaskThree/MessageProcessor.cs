using System.Threading.Channels;

namespace TaskThree;

public class MessageProcessor : IMessageProcessor, IMessageSender
{
    private readonly Channel<Message> _channel;
    private readonly IMessageHandler[] _messageHandler;
    private readonly int _batchCount;
    private readonly TimeSpan _timeout;

    public MessageProcessor(IMessageHandler[] messageHandler, int batchCount, TimeSpan timeout, int channelCapacity)
    {
        _messageHandler = messageHandler;
        _batchCount = batchCount;
        _timeout = timeout;

        _channel = Channel.CreateBounded<Message>(channelCapacity);
    }

    public void Complete()
    {
        _channel.Writer.Complete();
    }

    public async Task ProcessAsync(CancellationToken cancellationToken)
    {
        IAsyncEnumerable<IReadOnlyList<Message>> message_chunck = _channel.Reader
            .ReadAllAsync(cancellationToken)
            .ChunkAsync(_batchCount, _timeout);

        await foreach (IReadOnlyList<Message> messages in message_chunck)
        {
            foreach (IMessageHandler handler in _messageHandler)
                await handler.HandleAsync(messages, cancellationToken);
        }
    }

    public async ValueTask SendAsync(Message message, CancellationToken cancellationToken)
    {
        await _channel.Writer.WriteAsync(message);
    }
}
