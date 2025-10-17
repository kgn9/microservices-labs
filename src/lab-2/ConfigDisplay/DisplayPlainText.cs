namespace ConfigDisplay;

public class DisplayPlainText : IDisplay
{
    public void Display(string content)
    {
        Console.WriteLine(content);
    }
}
