namespace TaskThree;

public class Porgram
{
    public static async Task Main()
    {
        var implementation = new MessageProcessor([new ConsoleMessageHandler()]);

        implementation.BatchCount = 10;
        implementation.Timeout = new TimeSpan(0, 1, 0);

        MessageProcessor processor = implementation;
        IMessageSender sender = implementation;

        var messages = new List<Message>();

        for (int i = 0; i < 15; i++)
        {
            messages.Add(new Message(i.ToString(), i.ToString()));
        }

        var cancellationTokenSource = new CancellationTokenSource();
        CancellationToken token = cancellationTokenSource.Token;

        await Parallel.ForEachAsync(messages, sender.SendAsync);
        processor.Complete();
        await processor.ProcessAsync(token);
    }
}
