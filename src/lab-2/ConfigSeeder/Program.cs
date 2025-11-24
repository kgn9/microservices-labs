using ConfigSeeder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Net.Http.Json;
using System.Text.Json;

HostApplicationBuilder builder = Host.CreateApplicationBuilder();

builder.Services.AddHttpClient("Seeding client", client =>
{
    client.BaseAddress = new Uri("http://localhost:8080");
});

ServiceProvider provider = builder.Services.BuildServiceProvider();

IHttpClientFactory factory = provider.GetRequiredService<IHttpClientFactory>();

using HttpClient client = factory.CreateClient("Seeding client");

string uri = "/configurations";

using var reader = new StreamReader("configuration.json");
string json = await reader.ReadToEndAsync();
Dictionary<string, string>? items = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

if (items is not null)
{
    foreach (KeyValuePair<string, string> item in items)
    {
        var content = JsonContent.Create(new ConfigJson
        {
            Key = item.Key,
            Value = item.Value,
        });

        await client.PostAsync(uri, content);
    }
}