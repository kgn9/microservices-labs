namespace ConfigProvider;

public class CustomConfigurationProvider : ConfigurationProvider
{
    public IDictionary<string, string?> CurrentData { get; private set; }

    public CustomConfigurationProvider()
    {
        CurrentData = new Dictionary<string, string?>();
    }

    public override void Load()
    {
        Data = CurrentData;
    }

    public void Reload(IDictionary<string, string?> newData)
    {
        if (newData.OrderBy(x => x.Key).SequenceEqual(CurrentData.OrderBy(x => x.Key)))
            return;

        CurrentData = newData;
        Load();
        OnReload();
    }
}
