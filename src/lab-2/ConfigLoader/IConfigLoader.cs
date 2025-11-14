namespace ConfigLoader;

public interface IConfigLoader
{
    IAsyncEnumerable<KeyValuePair<string, string?>> GetConfigElements(CancellationToken token);
}
