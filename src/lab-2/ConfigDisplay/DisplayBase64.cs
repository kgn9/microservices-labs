using Spectre.Console;

namespace ConfigDisplay;

public class DisplayBase64 : IDisplay
{
    public void Display(string content)
    {
        var image = new CanvasImage(Convert.FromBase64String(content));
        AnsiConsole.Write(image);
    }
}
