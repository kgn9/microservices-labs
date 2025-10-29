using ConfigLoader.Models;
using Microsoft.Extensions.Options;
using Refit;

namespace ConfigLoader;

public class RefitConfigLoader : IConfigLoader
{
    private readonly HttpClient _httpClient;
    private readonly IOptions<Settings> _options;

    public RefitConfigLoader(
        HttpClient httpClient,
        IOptions<Settings> options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public async IAsyncEnumerable<KeyValuePair<string, string?>> GetConfigElements()
    {
        IConfigApiClient client = RestService.For<IConfigApiClient>(_httpClient);

        int pageSize = _options.Value.PageSize;
        string? pageToken = null;

        do
        {
            ConfigurationPage page = await client.GetConfigElements(pageSize, pageToken);
            pageToken = page.PageToken;

            foreach (ConfigurationItemDto item in page.Items)
                yield return new KeyValuePair<string, string?>(item.Key, item.Value);
        }
        while (pageToken is not null);
    }
}
