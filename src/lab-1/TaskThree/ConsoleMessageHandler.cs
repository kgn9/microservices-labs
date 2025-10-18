using System.Text;

namespace TaskThree;

public class ConsoleMessageHandler : IMessageHandler
{
    public async ValueTask HandleAsync(IEnumerable<Message> messages, CancellationToken cancellationToken)
    {
        string output = await MergeMessages(messages);
        Console.WriteLine(output);
    }

    private ValueTask<string> MergeMessages(IEnumerable<Message> messages)
    {
        var output = new StringBuilder();

        foreach (Message message in messages)
        {
            output.AppendLine($"Title: {message.Title}\nText: {message.Text}\n\n");
        }

        return ValueTask.FromResult(output.ToString());
    }
}
