using ConfigLoader;

namespace ConfigProvider;

public class Program
{
    public static async Task Main()
    {
        var loader = new RefitConfigLoader();
        var provider = new CustomConfigurationProvider();
        var updater = new ConfigUpdater(loader, provider);

        await updater.UpdateConfigurationAsync(new TimeSpan(0, 0, 10));
    }
}