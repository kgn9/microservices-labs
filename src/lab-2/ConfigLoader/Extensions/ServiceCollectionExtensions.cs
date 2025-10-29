using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ConfigLoader.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddManualLoader(this IServiceCollection collection, IConfiguration config)
    {
        collection.AddHttpClient<IConfigLoader, ManualConfigLoader>("Config", client =>
            client.BaseAddress = new Uri("http://localhost:8080"));
        collection.Configure<Settings>(config.GetSection("AppSettings"));

        return collection;
    }

    public static IServiceCollection AddRefitLoader(this IServiceCollection collection, IConfiguration config)
    {
        collection.AddHttpClient<IConfigLoader, RefitConfigLoader>("Config", client =>
            client.BaseAddress = new Uri("http://localhost:8080"));
        collection.Configure<Settings>(config.GetSection("AppSettings"));

        return collection;
    }
}
