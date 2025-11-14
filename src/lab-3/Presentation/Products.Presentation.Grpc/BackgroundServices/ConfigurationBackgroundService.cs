using ConfigProvider;

namespace Products.Presentation.Grpc.BackgroundServices;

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
