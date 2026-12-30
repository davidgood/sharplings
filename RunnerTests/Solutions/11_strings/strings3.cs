namespace sharplings._11_strings;

public class strings3
{
    static int CountWords(string sentence) => sentence.Split(' ').Length;
    static string UseSlashes(string list)
    {
        string[] parts = list.Split(',');
        return string.Join(" / ", parts);
    }

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(4, CountWords("the cat sat down"));
        Check.Equal("red / green / blue", UseSlashes("red,green,blue"));
    }
}
