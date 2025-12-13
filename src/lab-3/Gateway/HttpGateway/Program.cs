using HttpGateway.BackgroundServices;
using HttpGateway.Extensions;
using HttpGateway.Middlewares;
using HttpGateway.Models.Configuration;

WebApplicationBuilder builder = WebApplication.CreateBuilder();

builder.Services.AddConfigServer(builder.Configuration);
builder.Services.AddHostedService<ConfigurationBackgroundService>();
builder.Services.AddOptions();
builder.Services.Configure<GrpcClientConfig>(builder.Configuration.GetSection("Presentation:Grpc"));

builder.Services.AddLogging();
builder.Services.AddGrpc();
builder.Services.AddControllers();
builder.Services.AddGrpcClients();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.ConfigureSwaggerGen(conf => conf.UseAllOfForInheritance());

WebApplication app = builder.Build();

app.UseRouting();
app.UseMiddleware<GrpcExceptionToHttpCodeMiddleware>();
app.MapControllers();

app.UseSwagger();
app.UseSwaggerUI();

app.Run();