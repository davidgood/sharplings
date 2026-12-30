namespace sharplings._20_linq;

public class linq6
{
    static string[] Sort(string[] words) => words.OrderBy(w => w.Length).ThenBy(w => w).ToArray();
    static Dictionary<char, int> CountByLetter(string[] words) =>
        words.GroupBy(w => w[0]).ToDictionary(g => g.Key, g => g.Count());

    public static void Main()
    {
        string[] words = ["pear", "fig", "plum", "apple", "date"];

        // Keep these checks intact.
        Check.Sequence(["fig", "date", "pear", "plum", "apple"], Sort(words));
        var counts = CountByLetter(words);
        Check.Equal(4, counts.Count);
        Check.Equal(2, counts['p']);
        Check.Equal(1, counts['f']);
    }
}
