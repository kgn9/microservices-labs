using Xunit;

namespace Lab1.Tests;

public class TaskOneTests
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
        int[] collection = new[] { 1, 2, 3 };

        IEnumerable<IEnumerable<int>> result = collection.Zip();

        var resultList = result.ToList();
        int[] one = new[] { 1 };
        int[] two = new[] { 2 };
        int[] three = new[] { 3 };
        Assert.Equal(3, resultList.Count);
        Assert.Equal(one, resultList[0]);
        Assert.Equal(two, resultList[1]);
        Assert.Equal(three, resultList[2]);
    }

    [Fact]
    public async Task ZipAsyncNoArgsTest()
    {
        int[] arr = new[] { 1, 2, 3 };
        IAsyncEnumerable<int> collection = arr.ToAsyncEnumerable();

        int[][] result = await collection.ZipAsync(CancellationToken.None).ToArrayAsync();

        int[] one = new[] { 1 };
        int[] two = new[] { 2 };
        int[] three = new[] { 3 };
        Assert.Equal(3, result.Length);
        Assert.Equal(one, result[0]);
        Assert.Equal(two, result[1]);
        Assert.Equal(three, result[2]);
    }

    [Theory]
    [MemberData(nameof(EqualLengthCollectionsData))]
    public void ZipEqualSizedCollectionsTest<T>(T[] mainCollection, T[][] otherCollections, T[][] expected)
    {
        IEnumerable<IEnumerable<T>> result = mainCollection.Zip(otherCollections);

        var resultList = result.ToList();
        Assert.Equal(expected.Length, resultList.Count);
        for (int i = 0; i < expected.Length; i++)
        {
            Assert.Equal(expected[i], resultList[i]);
        }
    }

    [Theory]
    [MemberData(nameof(EqualLengthCollectionsData))]
    public async Task ZipAsyncEqualSizedCollectionsTest<T>(T[] mainCollection, T[][] otherCollections, T[][] expected)
    {
        IAsyncEnumerable<T> mainAsync = mainCollection.ToAsyncEnumerable();
        IAsyncEnumerable<T>[] otherAsync = otherCollections.Select(c => c.ToAsyncEnumerable()).ToArray();

        T[][] result = await mainAsync.ZipAsync(CancellationToken.None, otherAsync).ToArrayAsync();

        Assert.Equal(expected.Length, result.Length);
        for (int i = 0; i < expected.Length; i++)
        {
            Assert.Equal(expected[i], result[i]);
        }
    }

    [Theory]
    [MemberData(nameof(DifferentLengthCollectionsData))]
    public void ZipDifferentSizedCollectionsTest<T>(T[] mainCollection, T[][] otherCollections, T[][] expected)
    {
        IEnumerable<IEnumerable<T>> result = mainCollection.Zip(otherCollections);

        var resultList = result.ToList();
        Assert.Equal(expected.Length, resultList.Count);
        for (int i = 0; i < expected.Length; i++)
        {
            Assert.Equal(expected[i], resultList[i]);
        }
    }

    [Theory]
    [MemberData(nameof(DifferentLengthCollectionsData))]
    public async Task ZipAsyncDifferentSizedCollectionsTest<T>(T[] mainCollection, T[][] otherCollections, T[][] expected)
    {
        IAsyncEnumerable<T> mainAsync = mainCollection.ToAsyncEnumerable();
        IAsyncEnumerable<T>[] otherAsync = otherCollections.Select(c => c.ToAsyncEnumerable()).ToArray();

        T[][] result = await mainAsync.ZipAsync(CancellationToken.None, otherAsync).ToArrayAsync();

        Assert.Equal(expected.Length, result.Length);
        for (int i = 0; i < expected.Length; i++)
        {
            Assert.Equal(expected[i], result[i]);
        }
    }
}