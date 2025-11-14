using ConfigLoader.Extensions;
using ConfigProvider;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Products.Application.Extensions;
using Products.Contracts;
using Products.DataAccess.Extensions;
using Products.Models.Entities;
using Products.Presentation.Console;

HostApplicationBuilder builder = Host.CreateApplicationBuilder();

var configProvider = new CustomConfigurationProvider();

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
builder.Configuration.AddCustomConfig(configProvider);

builder.Services.Configure<Config>(builder.Configuration);
builder.Services.AddRefitLoader(builder.Configuration);
builder.Services.AddSingleton(configProvider);
builder.Services.AddConfigUpdater(builder.Configuration);
builder.Services.AddHostedService<ConfigurationBackgroundService>();

builder.Services.AddMigrations();
builder.Services.AddConnection(builder.Configuration);
builder.Services.AddRepositories();
builder.Services.AddServices();
builder.Services.AddLogging();
builder.Logging.AddConsole();

ServiceProvider provider = builder.Services.BuildServiceProvider();

IHost app = builder.Build();
await app.RunAsync();
await app.Services.MigrationsUp();

TestApp testApp = new(
    app.Services.GetRequiredService<IProductService>(),
    app.Services.GetRequiredService<IOrderService>());

IAsyncEnumerable<HistoryItem> items = await testApp.RunTestAsync();

await foreach (HistoryItem item in items)
{
    string historyRecord = $"""
    Record: {item.Id}
        Order: {item.OrderId}
        Kind:  {item.Kind.ToString()}
    """;

    Console.WriteLine(historyRecord);
}
