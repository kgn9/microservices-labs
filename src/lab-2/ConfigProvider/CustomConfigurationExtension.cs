namespace ConfigProvider;

public static class CustomConfigurationExtension
{
    public static IConfigurationBuilder AddCustomConfig(
        this IConfigurationBuilder builder, CustomConfigurationProvider provider)
    {
        var source = new CustomConfigurationSource(provider);
        builder.Add(source);
        return builder;
    }
}
