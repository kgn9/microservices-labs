using ConfigLoader.Models;
using Refit;

namespace ConfigLoader;

public interface IConfigApiClient
{
    [Get("/configurations")]
    Task<ConfigurationPage> GetConfigElements(int pageSize, string? pageToken, CancellationToken token);
}
