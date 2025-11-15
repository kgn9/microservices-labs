using ConfigLoader.Extensions;
using ConfigProvider;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Products.Application.Extensions;
using Products.DataAccess;
using Products.DataAccess.Extensions;
using Products.Presentation.ConsoleApp;

HostApplicationBuilder builder = Host.CreateApplicationBuilder();

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

var configProvider = new CustomConfigurationProvider();

builder.Configuration.AddCustomConfig(configProvider);
builder.Services.AddSingleton(configProvider);
builder.Services.AddRefitLoader(builder.Configuration);
builder.Services.AddConfigUpdater(builder.Configuration);
builder.Services.AddHostedService<ConfigurationBackgroundService>();
builder.Services.AddOptions();
builder.Services.Configure<Connection>(builder.Configuration);

builder.Services.AddConnection(builder.Configuration);
builder.Services.AddMigrations();
builder.Services.AddRepositories();
builder.Services.AddServices();
builder.Services.AddLogging();
builder.Logging.AddConsole();

builder.Services.AddSingleton<TestApp>();

IHost app = builder.Build();

await app.StartAsync();
await app.Services.MigrationsUp();
await app.Services.GetRequiredService<TestApp>().RunTestAsync();
await app.Services.MigrationsDown(0);
await app.StopAsync();