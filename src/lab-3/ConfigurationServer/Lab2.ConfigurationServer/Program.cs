using Lab2.ConfigurationServer.BackgroundServices;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddHostedService<ConfigBackgroundService>();

WebApplication app = builder.Build();

app.Run();
