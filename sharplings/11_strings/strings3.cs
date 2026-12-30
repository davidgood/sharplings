namespace sharplings._11_strings;

public class strings3
{
    // TODO: Count the words, then change the commas in a list to slashes.
    static int CountWords(string sentence) => 0;
    static string UseSlashes(string list)
    {
        string[] parts = [list];
        return string.Join(" / ", parts);
    }

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(4, CountWords("the cat sat down"));
        Check.Equal("red / green / blue", UseSlashes("red,green,blue"));
    }
}
