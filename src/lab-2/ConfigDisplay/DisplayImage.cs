using Spectre.Console;

namespace ConfigDisplay;

public class DisplayImage : IDisplay
{
    public void Display(string content)
    {
        using var client = new HttpClient();
        var image = new CanvasImage(client.GetByteArrayAsync(content).Result);
        AnsiConsole.Write(image);
    }
}
