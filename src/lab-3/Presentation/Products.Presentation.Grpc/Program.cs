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

WebApplication app = builder.Build();

await app.Services.MigrationsUp();

app.UseRouting();
app.UsePresentation();

app.Run();