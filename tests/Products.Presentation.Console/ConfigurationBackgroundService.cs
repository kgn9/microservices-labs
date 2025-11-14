using ConfigProvider;
using Microsoft.Extensions.Hosting;

namespace Products.Presentation.ConsoleApp;

public class ConfigurationBackgroundService : BackgroundService
{
    private readonly ConfigUpdater _configUpdater;

    public ConfigurationBackgroundService(ConfigUpdater configUpdater)
    {
        _configUpdater = configUpdater;
    }

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        await _configUpdater.LoadSingleAsync();
        await base.StartAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Console.WriteLine("Background service started");
        await _configUpdater.UpdateConfigurationAsync();
    }
}
