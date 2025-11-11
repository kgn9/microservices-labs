using Products.Application.Extensions;
using Products.DataAccess.Extensions;
using Products.Presentation.Grpc.Extensions;

WebApplicationBuilder builder = WebApplication.CreateBuilder();

builder.Services.AddLogging();
builder.Services.AddMigrations(builder.Configuration);
builder.Services.AddConnection(builder.Configuration);
builder.Services.AddRepositories();
builder.Services.AddServices();
builder.Services.AddPresentation();

// ServiceProvider provider = builder.Services.BuildServiceProvider();

// await provider.MigrationsUp();
WebApplication app = builder.Build();

app.UseRouting();
app.UsePresentation();

await app.RunAsync();