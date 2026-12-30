namespace sharplings._20_linq;

public class linq6
{
    // TODO: Sort by length and then alphabetically. Count the words for each first letter.
    static string[] Sort(string[] words) => words;
    static Dictionary<char, int> CountByLetter(string[] words) => [];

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
