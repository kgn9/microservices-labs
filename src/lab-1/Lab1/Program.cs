namespace Lab1;

public class Program
{
    public static async Task Main()
    {
        var a = new List<int> { 1, 2, 3, 4 };
        var b = new List<int> { 1 };

        IAsyncEnumerable<int> x = AsyncEnumerable.Range(1, 4);
        IAsyncEnumerable<int> y = AsyncEnumerable.Range(11, 4);

        Console.WriteLine("Hello, World!");
        IEnumerable<IEnumerable<int>> mergedList = a.Zip(b).ToList();
        Console.WriteLine("Merging is done");

        var cts = new CancellationTokenSource();
        List<int[]> mergedListAsync = await x.ZipAsync(cts.Token, y).ToListAsync();

        foreach (IEnumerable<int> c in mergedList)
        {
            Console.Write("{ ");

            foreach (int i in c)
            {
                Console.Write($"{i}, ");
            }

            Console.Write("}\n");
        }

        foreach (int[] c in mergedListAsync)
        {
            Console.Write("{ ");

            foreach (int i in c)
            {
                Console.Write($"{i}, ");
            }

            Console.Write("}\n");
        }

        Console.WriteLine("Finished");

        var collection = new List<int> { 1, 2, 3, 4 };
        var otherCollection = new List<int> { };

        var expectedCollection = new List<IEnumerable<int>>
        {
            new List<int> { 1 },
            new List<int> { 2 },
            new List<int> { 3 },
            new List<int> { 4 },
        };

        IEnumerable<IEnumerable<int>> resultCollection = collection.Zip(otherCollection).ToList();

        foreach (IEnumerable<int> c in resultCollection)
        {
            Console.Write("{ ");

            foreach (int i in c)
            {
                Console.Write($"{i}, ");
            }

            Console.Write("}\n");
        }
    }
}