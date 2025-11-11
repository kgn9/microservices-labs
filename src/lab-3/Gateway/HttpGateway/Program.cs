using HttpGateway.Extensions;
using HttpGateway.Models.Configuration;

WebApplicationBuilder builder = WebApplication.CreateBuilder();

builder.Configuration.AddJsonFile("appsettings.json");
builder.Services.Configure<GrpcClientConfig>(builder.Configuration.GetSection("ClientConfig"));

builder.Services.AddLogging();
builder.Services.AddGrpc();
builder.Services.AddControllers();
builder.Services.AddGrpcClients();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.ConfigureSwaggerGen(conf =>
{
    conf.UseAllOfForInheritance();
});

WebApplication app = builder.Build();

app.UseRouting();
app.MapControllers();

app.UseSwagger();
app.UseSwaggerUI();

app.Run();