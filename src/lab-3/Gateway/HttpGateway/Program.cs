WebApplicationBuilder builder = WebApplication.CreateBuilder();

builder.Services.AddGrpc();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.ConfigureSwaggerGen(conf =>
{
    conf.UseAllOfForInheritance();
});

WebApplication app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.Run();
