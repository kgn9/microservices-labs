namespace TaskThree;

public class ConsoleMessageHandler : IMessageHandler
{
    public async ValueTask HandleAsync(IEnumerable<Message> messages, CancellationToken cancellationToken)
    {
        string output = await MergeMessages(messages);
        Console.WriteLine(output);
    }

    public ValueTask<string> MergeMessages(IEnumerable<Message> messages)
    {
        string output = string.Empty;

        foreach (Message message in messages)
        {
            output += $"Title: {message.Title}\nText: {message.Text}\n\n";
        }

        return ValueTask.FromResult(output);
    }
}
