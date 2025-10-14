using ConfigLoader;

namespace ConfigProvider;

public class ConfigUpdater
{
    private readonly IConfigLoader _configLoader;
    private readonly CustomConfigurationProvider _configurationProvider;

    public ConfigUpdater(IConfigLoader configLoader, CustomConfigurationProvider configurationProvider)
    {
        _configLoader = configLoader;
        _configurationProvider = configurationProvider;
    }

    public async Task UpdateConfigurationAsync(TimeSpan interval)
    {
        var timer = new PeriodicTimer(interval);

        while (await timer.WaitForNextTickAsync())
        {
            IDictionary<string, string?> data = await _configLoader.GetConfigElements(2);

            foreach (KeyValuePair<string, string?> item in data)
                Console.WriteLine(item.Key + ":" + item.Value);
            Console.WriteLine();

            _configurationProvider.Reload(data);
        }
    }
}
