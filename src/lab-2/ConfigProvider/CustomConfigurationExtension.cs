using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ConfigProvider;

public static class CustomConfigurationExtension
{
    public static IConfigurationBuilder AddCustomConfig(
        this IConfigurationBuilder builder,
        CustomConfigurationProvider provider)
    {
        var source = new CustomConfigurationSource(provider);
        builder.Add(source);

        return builder;
    }

    public static IServiceCollection AddConfigUpdater(this IServiceCollection collection, IConfiguration config)
    {
        collection.Configure<ProviderSettings>(config.GetSection("Config"));
        collection.AddSingleton<ConfigUpdater>();

        return collection;
    }
}
