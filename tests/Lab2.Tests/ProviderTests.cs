using ConfigProvider;
using FluentAssertions;
using Microsoft.Extensions.Primitives;
using Xunit;

namespace Lab2.Tests;

public class ProviderTests
{
    [Fact]
    public void Add_config_item_to_empty_provider()
    {
        // Arrange
        var provider = new CustomConfigurationProvider();
        IChangeToken token = provider.GetReloadToken();

        // Act
        var data = new Dictionary<string, string?> { { "username", "admin" } };
        provider.Reload(data);

        // Assert
        data.ShouldBeEquivalentTo(provider.GetCurrentData());
        token.HasChanged.Should().BeTrue();
    }

    [Fact]
    public void Passing_same_item_doesnt_update_config()
    {
        // Arrange
        var provider = new CustomConfigurationProvider();
        var data = new Dictionary<string, string?> { { "username", "admin" } };
        provider.Reload(data);
        IChangeToken token = provider.GetReloadToken();

        // Act
        provider.Reload(data);

        // Assert
        data.ShouldBeEquivalentTo(provider.GetCurrentData());
        token.HasChanged.Should().BeFalse();
    }

    [Fact]
    public void Passing_item_with_same_key_but_different_value_updates_config()
    {
        // Arrange
        var provider = new CustomConfigurationProvider();
        var data = new Dictionary<string, string?> { { "username", "admin" } };
        provider.Reload(data);
        IChangeToken token = provider.GetReloadToken();

        // Act
        data = new Dictionary<string, string?> { { "username", "user" } };
        provider.Reload(data);

        // Assert
        data.ShouldBeEquivalentTo(provider.GetCurrentData());
        token.HasChanged.Should().BeTrue();
    }

    [Fact]
    public void Passing_empty_collection_to_non_empty_provider_updates_config()
    {
        // Arrange
        var provider = new CustomConfigurationProvider();
        var data = new Dictionary<string, string?> { { "username", "admin" } };
        provider.Reload(data);
        IChangeToken token = provider.GetReloadToken();

        // Act
        data = new Dictionary<string, string?>();
        provider.Reload(data);

        // Assert
        data.ShouldBeEquivalentTo(provider.GetCurrentData());
        token.HasChanged.Should().BeTrue();
    }

    [Fact]
    public void Passing_collections_with_different_sizes_updates_config()
    {
        // Arrange
        var provider = new CustomConfigurationProvider();
        var data = new Dictionary<string, string?> { { "username", "admin" } };
        provider.Reload(data);
        IChangeToken token = provider.GetReloadToken();

        // Act
        data = new Dictionary<string, string?> { { "username", "admin" }, { "password", "admiin" } };
        provider.Reload(data);

        // Assert
        data.ShouldBeEquivalentTo(provider.GetCurrentData());
        token.HasChanged.Should().BeTrue();
    }
}
