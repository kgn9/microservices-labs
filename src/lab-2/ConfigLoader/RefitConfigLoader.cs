using ConfigLoader.Models;
using Microsoft.Extensions.Options;
using Refit;
using System.Runtime.CompilerServices;

namespace ConfigLoader;

public class RefitConfigLoader : IConfigLoader
{
    private readonly HttpClient _httpClient;
    private readonly IOptions<LoaderSettings> _options;

    public RefitConfigLoader(
        HttpClient httpClient,
        IOptions<LoaderSettings> options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public async IAsyncEnumerable<KeyValuePair<string, string?>> GetConfigElements(
        [EnumeratorCancellation] CancellationToken token)
    {
        IConfigApiClient client = RestService.For<IConfigApiClient>(_httpClient);

        int pageSize = _options.Value.PageSize;
        string? pageToken = null;

        do
        {
            ConfigurationPage page = await client.GetConfigElements(pageSize, pageToken, token);
            pageToken = page.PageToken;

            foreach (ConfigurationItemDto item in page.Items)
                yield return new KeyValuePair<string, string?>(item.Key, item.Value);
        }
        while (pageToken is not null);
    }
}
