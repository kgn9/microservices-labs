using ConfigProvider;
using Microsoft.Extensions.Hosting;

namespace Products.Presentation.Console;

public class ConfigurationBackgroundService : BackgroundService
{
    private readonly ConfigUpdater _configUpdater;

    public ConfigurationBackgroundService(ConfigUpdater configUpdater)
    {
        _configUpdater = configUpdater;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await _configUpdater.UpdateConfigurationAsync();
    }
}
