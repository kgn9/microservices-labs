using ConfigLoader.Models;

namespace ConfigLoader;

public interface IConfigLoader
{
    Task<List<ConfigurationItemDto>> GetConfigElements(int pageSize);
}
