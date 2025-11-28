using Products.Application.Extensions;
using Products.DataAccess;
using Products.DataAccess.Extensions;
using Products.Presentation.Grpc.BackgroundServices;
using Products.Presentation.Grpc.Extensions;
using Products.Presentation.Kafka.Extensions;

WebApplicationBuilder builder = WebApplication.CreateBuilder();

builder.Services.AddConfigServer(builder.Configuration);
builder.Services.AddHostedService<ConfigurationBackgroundService>();
builder.Services.AddOptions();
builder.Services.Configure<Connection>(builder.Configuration.GetSection("Infrastructure:Persistence"));
builder.Services.AddLogging();
builder.Services.AddConnection(builder.Configuration);
builder.Services.AddRepositories();
builder.Services.AddServices();
builder.Services.AddKafkaPresentation(builder.Configuration);
builder.Services.AddGrpcPresentation();
builder.Services.AddMigrations();

WebApplication app = builder.Build();

app.UseRouting();
app.UsePresentation();

await app.StartAsync();
await app.Services.MigrationsUp();
await app.WaitForShutdownAsync();