using ConfigLoader.Models;

namespace ConfigLoader;

public class Program
{
    public static async Task Main()
    {
        var loader = new RefitConfigLoader();
        List<ConfigurationItemDto> items = await loader.GetConfigElements(2);

        foreach (ConfigurationItemDto item in items)
            Console.WriteLine(item.Key + ":" + item.Value);
    }
}