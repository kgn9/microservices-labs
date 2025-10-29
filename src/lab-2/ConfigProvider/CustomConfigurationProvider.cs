using Microsoft.Extensions.Configuration;

namespace ConfigProvider;

public class CustomConfigurationProvider : ConfigurationProvider
{
    public override void Load()
    {
    }

    public void Reload(IDictionary<string, string?> newData)
    {
        if (newData.OrderBy(x => x.Key).SequenceEqual(Data.OrderBy(x => x.Key)))
            return;
        Data = newData;
        Load();
        OnReload();
    }

    public IDictionary<string, string?> GetCurrentData()
    {
        return Data;
    }
}
