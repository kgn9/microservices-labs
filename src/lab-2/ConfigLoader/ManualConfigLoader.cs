using ConfigLoader.Models;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace ConfigLoader;

public class ManualConfigLoader : IConfigLoader
{
    private readonly HttpClient _httpClient;
    private readonly IOptions<LoaderSettings> _options;

    public ManualConfigLoader(
        HttpClient httpClient,
        IOptions<LoaderSettings> options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public async IAsyncEnumerable<KeyValuePair<string, string?>> GetConfigElements(
        [EnumeratorCancellation] CancellationToken token)
    {
        int pageSize = _options.Value.PageSize;
        string? pageToken = null;

        do
        {
            string url = $"/configurations?pageSize={pageSize}&pageToken={pageToken}";
            HttpResponseMessage response = await _httpClient.GetAsync(url);

            ConfigurationPage page = await response.Content.ReadFromJsonAsync<ConfigurationPage>(token);
            pageToken = page.PageToken;

            foreach (ConfigurationItemDto item in page.Items)
                yield return new KeyValuePair<string, string?>(item.Key, item.Value);
        }
        while (pageToken is not null);
    }
}
