using ConfigProvider;

namespace Lab2.ConfigurationServer.BackgroundServices;

public class ConfigBackgroundService : BackgroundService
{
    private readonly ConfigUpdater _configUpdater;

    public ConfigBackgroundService(ConfigUpdater configUpdater)
    {
        _configUpdater = configUpdater;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await _configUpdater.UpdateConfigurationAsync();
    }
}
