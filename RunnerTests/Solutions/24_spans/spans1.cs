namespace sharplings._24_spans;

public class spans1
{
    static bool IsColor(ReadOnlySpan<char> word) => word is "green" or "blue" or "red";

    public static void Main()
    {
        string word = "color:green";
        bool known = IsColor(word.AsSpan(6));

        // Keep these checks intact.
        Check.True(known);
    }
}
