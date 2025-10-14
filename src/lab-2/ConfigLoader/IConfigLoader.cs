namespace ConfigLoader;

public interface IConfigLoader
{
    Task<IDictionary<string, string?>> GetConfigElements(int pageSize);
}
