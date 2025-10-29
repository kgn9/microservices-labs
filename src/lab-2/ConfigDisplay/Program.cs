using ConfigDisplay;
using ConfigLoader.Extensions;
using ConfigProvider;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

HostApplicationBuilder builder = Host.CreateApplicationBuilder();

var provider = new CustomConfigurationProvider();

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
builder.Configuration.AddCustomConfig(provider);
builder.Services.Configure<Config>(builder.Configuration);
builder.Services.AddRefitLoader(builder.Configuration);
builder.Services.AddSingleton(provider);
builder.Services.AddConfigUpdater(builder.Configuration);

IHost app = builder.Build();

IOptionsMonitor<Config> monitor = app.Services.GetRequiredService<IOptionsMonitor<Config>>();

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

ConfigUpdater updater = app.Services.GetRequiredService<ConfigUpdater>();
await Task.Run(updater.UpdateConfigurationAsync);

app.Run();