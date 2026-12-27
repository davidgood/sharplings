namespace csharplings._19_smart_pointers;

public class arc1
{
    // TODO: Share one read-only collection across all ten tasks.
    public static void Main()
    {
        var numbers = Array.AsReadOnly(Enumerable.Range(1, 100).ToArray());
        var tasks = Enumerable.Range(0, 10).Select(i => Task.Run(() =>
        {
            var shared = Array.AsReadOnly(numbers.ToArray());
            return (shared, sum: shared.Where(n => n % 10 == i).Sum());
        })).ToArray();
        var results = Task.WhenAll(tasks).GetAwaiter().GetResult();

        // Keep these checks intact.
        if (!(results.All(r => ReferenceEquals(r.shared, numbers)) && results.Sum(r => r.sum) == 5050))
            throw new Exception("Check failed: results.All(r => ReferenceEquals(r.shared, numbers)) && results.Sum(r => r.sum) == 5050");
    }
}
