using FluentAssertions;
using System.Collections.ObjectModel;
using TaskOne;
using Xunit;

namespace Lab1.Tests;

public class ZipExtensionTests
{
    public static IEnumerable<object[]> EqualLengthCollectionsData()
    {
        yield return new object[]
        {
            new[] { 1, 2, 3 },
            new[] { new[] { 10, 20, 30 }, new[] { 100, 200, 300 } },
            new[]
            {
                new[] { 1, 10, 100 },
                new[] { 2, 20, 200 },
                new[] { 3, 30, 300 },
            },
        };

        yield return new object[]
        {
            new[] { "a", "b", "c" },
            new[] { new[] { "A", "B", "C" } },
            new[]
            {
                new[] { "a", "A" },
                new[] { "b", "B" },
                new[] { "c", "C" },
            },
        };
    }

    public static IEnumerable<object[]> DifferentLengthCollectionsData()
    {
        yield return new object[]
        {
            new[] { 1, 2, 3, 4 },
            new[] { new[] { 10, 20 } },
            new[]
            {
                new[] { 1, 10 },
                new[] { 2, 20 },
            },
        };

        yield return new object[]
        {
            new[] { 1, 2 },
            new[] { new[] { 10, 20, 30 }, new[] { 100 } },
            new[]
            {
                new[] { 1, 10, 100 },
            },
        };
    }

    [Fact]
    public void ZipNoArgsTest()
    {
        // Arrange
        int[] collection = new[] { 1, 2, 3 };
        int[][] expected = new[] { new[] { 1 }, new[] { 2 }, new[] { 3 } };

        // Act
        var result = collection.ZipExtended().ToList();

        // Assert
        result.Select(x => x.Single()).Should().Equal(1, 2, 3);
    }

    [Fact]
    public async Task ZipAsyncNoArgsTest()
    {
        // Arrange
        int[] arr = new[] { 1, 2, 3 };
        IAsyncEnumerable<int> collection = arr.ToAsyncEnumerable();
        var expectedCollection = new Collection<int[]>();
        int[][] expected = new[] { new[] { 1 }, new[] { 2 }, new[] { 3 } };

        // Act
        int[][] result = await collection.ZipAsync(CancellationToken.None).ToArrayAsync();

        // Assert
        result.Select(x => x.Single()).Should().Equal(1, 2, 3);
    }

    [Theory]
    [MemberData(nameof(EqualLengthCollectionsData))]
    public void ZipEqualSizedCollectionsTest<T>(T[] mainCollection, T[][] otherCollections, T[][] expected)
    {
        // Act
        var result = mainCollection.ZipExtended(otherCollections).ToList();

        // Assert
        result.Should().Equal(expected, (a, b) => a.SequenceEqual(b));
    }

    [Theory]
    [MemberData(nameof(EqualLengthCollectionsData))]
    public async Task ZipAsyncEqualSizedCollectionsTest<T>(T[] mainCollection, T[][] otherCollections, T[][] expected)
    {
        // Arrange
        IAsyncEnumerable<T> mainAsync = mainCollection.ToAsyncEnumerable();
        IAsyncEnumerable<T>[] otherAsync = otherCollections.Select(c => c.ToAsyncEnumerable()).ToArray();

        // Act
        T[][] result = await mainAsync.ZipAsync(CancellationToken.None, otherAsync).ToArrayAsync();

        // Assert
        result.Should().Equal(expected, (a, b) => a.SequenceEqual(b));
    }

    [Theory]
    [MemberData(nameof(DifferentLengthCollectionsData))]
    public void ZipDifferentSizedCollectionsTest<T>(T[] mainCollection, T[][] otherCollections, T[][] expected)
    {
        // Act
        var result = mainCollection.ZipExtended(otherCollections).ToList();

        // Assert
        result.Should().Equal(expected, (a, b) => a.SequenceEqual(b));
    }

    [Theory]
    [MemberData(nameof(DifferentLengthCollectionsData))]
    public async Task ZipAsyncDifferentSizedCollectionsTest<T>(T[] mainCollection, T[][] otherCollections, T[][] expected)
    {
        // Arrange
        IAsyncEnumerable<T> mainAsync = mainCollection.ToAsyncEnumerable();
        IAsyncEnumerable<T>[] otherAsync = otherCollections.Select(c => c.ToAsyncEnumerable()).ToArray();

        // Act
        T[][] result = await mainAsync.ZipAsync(CancellationToken.None, otherAsync).ToArrayAsync();

        // Assert
        result.Should().Equal(expected, (a, b) => a.SequenceEqual(b));
    }
}