namespace csharplings._05_vecs;

public class vecs2
{
    // TODO: Double each input in both implementations.
    static List<int> Loop(int[] input)
    {
        var result = new List<int>();
        foreach (int n in input)
            result.Add(n);
        return result;
    }

    static List<int> Map(int[] input) => input.Select(n => n + 1).ToList();

    public static void Main()
    {
        int[] input = [2, 4, 6, 8, 10];

        // Keep these checks intact.
        if (!(Loop(input).SequenceEqual([4, 8, 12, 16, 20])))
            throw new Exception("Check failed: Loop(input).SequenceEqual([4, 8, 12, 16, 20])");
        if (!(Map(input).SequenceEqual(Loop(input))))
            throw new Exception("Check failed: Map(input).SequenceEqual(Loop(input))");
    }
}
