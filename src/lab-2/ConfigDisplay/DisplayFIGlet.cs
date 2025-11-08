using Spectre.Console;

namespace ConfigDisplay;

public class DisplayFIGlet : IDisplay
{
    public void Display(string content)
    {
        AnsiConsole.Write(new FigletText(content));
    }
}
