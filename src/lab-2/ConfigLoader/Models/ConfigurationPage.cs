namespace ConfigLoader.Models;

public record struct ConfigurationPage(IReadOnlyCollection<ConfigurationItemDto> Items, string PageToken);