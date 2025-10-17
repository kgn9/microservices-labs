using ConfigLoader.Models;
using System.Text.Json;

namespace ConfigLoader;

public class ManualConfigLoader : IConfigLoader
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly JsonSerializerOptions _options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };

    public ManualConfigLoader()
    {
        var collection = new ServiceCollection();
        collection.AddHttpClient();

        ServiceProvider provider = collection.BuildServiceProvider();
        _httpClientFactory = provider.GetRequiredService<IHttpClientFactory>();
    }

    public async Task<IDictionary<string, string?>> GetConfigElements(int pageSize = 1)
    {
        using HttpClient httpClient = _httpClientFactory.CreateClient();
        httpClient.BaseAddress = new Uri("http://localhost:8080");

        string? pageToken = null;
        var itemDtos = new Dictionary<string, string?>();

        do
        {
            string url = $"/configurations?pageSize={pageSize}&pageToken={pageToken}";
            HttpResponseMessage response = await httpClient.GetAsync(url);

            string json = await response.Content.ReadAsStringAsync();
            ConfigurationPage page = JsonSerializer.Deserialize<ConfigurationPage>(
                json,
                _options);

            pageToken = page.PageToken;

            foreach (ConfigurationItemDto item in page.Items)
                itemDtos.Add(item.Key, item.Value);
        }
        while (pageToken is not null);

        return itemDtos;
    }
}
