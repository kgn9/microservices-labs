using ConfigLoader.Extensions;
using ConfigProvider;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Products.Application.Extensions;
using Products.DataAccess.Extensions;
using Products.Presentation.Console;

HostApplicationBuilder builder = Host.CreateApplicationBuilder();

var configProvider = new CustomConfigurationProvider();

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
builder.Configuration.AddCustomConfig(configProvider);

builder.Services.Configure<Config>(builder.Configuration);
builder.Services.AddRefitLoader(builder.Configuration);
builder.Services.AddSingleton(configProvider);
builder.Services.AddConfigUpdater(builder.Configuration);

builder.Services.AddMigrations(builder.Configuration);
builder.Services.AddConnection();
builder.Services.AddRepositories();
builder.Services.AddServices();

ServiceProvider provider = builder.Services.BuildServiceProvider();

await provider.MigrationsUp();

IHost app = builder.Build();