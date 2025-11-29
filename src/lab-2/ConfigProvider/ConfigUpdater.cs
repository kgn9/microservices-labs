using ConfigLoader;
using Microsoft.Extensions.Options;

namespace ConfigProvider;

public class ConfigUpdater
{
    private readonly IConfigLoader _configLoader;
    private readonly CustomConfigurationProvider _configurationProvider;
    private readonly IOptions<ProviderSettings> _options;

    public ConfigUpdater(
        IConfigLoader configLoader,
        CustomConfigurationProvider configurationProvider,
        IOptions<ProviderSettings> options)
    {
        _configLoader = configLoader;
        _configurationProvider = configurationProvider;
        _options = options;
    }

    public async Task LoadSingleAsync()
    {
        CancellationTokenSource source = new();
        Dictionary<string, string?> data = await _configLoader.GetConfigElements(source.Token)
            .ToDictionaryAsync(x => x.Key, x => x.Value);

        _configurationProvider.Reload(data);
    }

    public async Task UpdateConfigurationAsync()
    {
        TimeSpan interval = _options.Value.Interval;
        var timer = new PeriodicTimer(interval);

        do
        {
            CancellationTokenSource source = new();
            Dictionary<string, string?> data = await _configLoader.GetConfigElements(source.Token)
                .ToDictionaryAsync(x => x.Key, x => x.Value);

            _configurationProvider.Reload(data);
        }
        while (await timer.WaitForNextTickAsync());
    }
}
