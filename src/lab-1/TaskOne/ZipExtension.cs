using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace TaskOne;

public static class ZipExtension
{
    public static IEnumerable<IEnumerable<T>> ZipExtended<T>(
        this IEnumerable<T> collection,
        params IEnumerable<T>[] otherCollections)
    {
        IEnumerator<T> collectionEnumerator = collection.GetEnumerator();
        var enumeratorList = new List<IEnumerator<T>>();

        foreach (IEnumerable<T> c in otherCollections)
            enumeratorList.Add(c.GetEnumerator());

        try
        {
            while (collectionEnumerator.MoveNext())
            {
                var elements = new Collection<T> { collectionEnumerator.Current };

                foreach (IEnumerator<T> e in enumeratorList)
                {
                    if (e.MoveNext())
                        elements.Add(e.Current);
                    else yield break;
                }

                yield return elements;
            }
        }
        finally
        {
            foreach (IEnumerator<T> e in enumeratorList)
                e.Dispose();
        }
    }

    public static async IAsyncEnumerable<T[]> ZipAsync<T>(
        this IAsyncEnumerable<T> collection,
        [EnumeratorCancellation] CancellationToken cancellationToken,
        params IAsyncEnumerable<T>[] otherCollections)
    {
        IAsyncEnumerator<T> collectionEnumerator = collection.GetAsyncEnumerator(cancellationToken);
        var enumeratorList = new List<IAsyncEnumerator<T>>();

        foreach (IAsyncEnumerable<T> c in otherCollections)
            enumeratorList.Add(c.GetAsyncEnumerator(cancellationToken));

        try
        {
            while (await collectionEnumerator.MoveNextAsync(cancellationToken))
            {
                var elements = new Collection<T> { collectionEnumerator.Current };
                var tasks = new List<Task<bool>>();

                foreach (IAsyncEnumerator<T> e in enumeratorList)
                {
                    tasks.Add(e.MoveNextAsync(cancellationToken).AsTask());
                }

                bool[] list = await Task.WhenAll(tasks);

                foreach (bool b in list)
                {
                    if (!b)
                        yield break;
                }

                foreach (IAsyncEnumerator<T> e in enumeratorList)
                    elements.Add(e.Current);

                yield return elements.ToArray();
            }
        }
        finally
        {
            foreach (IAsyncEnumerator<T> e in enumeratorList)
                await e.DisposeAsync().ConfigureAwait(false);
        }
    }
}