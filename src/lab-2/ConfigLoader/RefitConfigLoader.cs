using ConfigLoader.Models;
using Refit;

namespace ConfigLoader;

public class RefitConfigLoader : IConfigLoader
{
    public async Task<IDictionary<string, string?>> GetConfigElements(int pageSize)
    {
        IConfigApiClient client = RestService.For<IConfigApiClient>("http://localhost:8080");

        string? pageToken = null;
        var itemDtos = new Dictionary<string, string?>();

        do
        {
            ConfigurationPage page = await client.GetConfigElements(pageSize, pageToken);
            pageToken = page.PageToken;

            foreach (ConfigurationItemDto item in page.Items)
                itemDtos.Add(item.Key, item.Value);
        }
        while (pageToken is not null);

        return itemDtos;
    }
}
