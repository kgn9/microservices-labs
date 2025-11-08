using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ConfigLoader.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddManualLoader(this IServiceCollection collection, IConfiguration config)
    {
        collection.AddHttpClient<IConfigLoader, ManualConfigLoader>("Config", client =>
        {
            ServiceProvider provider = collection.BuildServiceProvider();
            IOptions<LoaderSettings> options = provider.GetRequiredService<IOptions<LoaderSettings>>();
            LoaderSettings loaderSettings = options.Value;

            client.BaseAddress = new Uri(loaderSettings.Uri);
        });
        collection.Configure<LoaderSettings>(config.GetSection("Config"));

        return collection;
    }

    public static IServiceCollection AddRefitLoader(this IServiceCollection collection, IConfiguration config)
    {
        collection.AddHttpClient<IConfigLoader, RefitConfigLoader>("Config", client =>
        {
            ServiceProvider provider = collection.BuildServiceProvider();
            IOptions<LoaderSettings> options = provider.GetRequiredService<IOptions<LoaderSettings>>();
            LoaderSettings loaderSettings = options.Value;

            client.BaseAddress = new Uri(loaderSettings.Uri);
        });
        collection.Configure<LoaderSettings>(config.GetSection("Config"));

        return collection;
    }
}
