namespace sharplings._06_lists;

public class lists2
{
    static List<int> Loop(int[] input)
    {
        var result = new List<int>();
        foreach (int n in input)
            result.Add(n * 2);
        return result;
    }

    static List<int> Map(int[] input) => input.Select(n => n * 2).ToList();

    public static void Main()
    {
        int[] input = [2, 4, 6, 8, 10];

        // Keep these checks intact.
        Check.Sequence([4, 8, 12, 16, 20], Loop(input));
        Check.Sequence(Loop(input), Map(input));
    }
}
