namespace ConfigLoader.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddManualLoader(this IServiceCollection collection)
    {
        collection.AddScoped<IConfigLoader, ManualConfigLoader>();

        return collection;
    }

    public static IServiceCollection AddRefitLoder(this IServiceCollection collection)
    {
        collection.AddScoped<IConfigLoader, RefitConfigLoader>();

        return collection;
    }
}
