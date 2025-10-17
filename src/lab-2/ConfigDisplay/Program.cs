using ConfigDisplay;
using ConfigLoader;
using ConfigLoader.Extensions;
using ConfigProvider;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

var loader = new RefitConfigLoader();
var provider = new CustomConfigurationProvider();
var updater = new ConfigUpdater(loader, provider);
var interval = new TimeSpan(0, 0, 5);

HostApplicationBuilder builder = Host.CreateApplicationBuilder();
builder.Services.AddRefitLoder();
builder.Configuration.AddCustomConfig(provider);
builder.Services.Configure<Config>(builder.Configuration);
ServiceProvider serviceCollection = builder.Services.BuildServiceProvider();
IOptionsMonitor<Config> monitor = serviceCollection.GetRequiredService<IOptionsMonitor<Config>>();
IHost host = builder.Build();

monitor.OnChange(x =>
{
    IDisplay display = x.Type switch
    {
        "FIGlet" => new DisplayFIGlet(),
        "URL" => new DisplayImage(),
        "Base64" => new DisplayBase64(),
        _ => new DisplayPlainText(),
    };

    try
    {
        display.Display(x.Content);
    }
    catch (Exception e)
    {
        Console.WriteLine("Display Exception: " + e.Message);
    }
});

await Task.Run(() => updater.UpdateConfigurationAsync(interval));
host.Run();