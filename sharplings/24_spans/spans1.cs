namespace sharplings._24_spans;

public class spans1
{
    // TODO: Pass a view of the color without allocating a substring.
    static bool IsColor(ReadOnlySpan<char> word) => word is "green" or "blue" or "red";

    public static void Main()
    {
        string word = "color:green";
        bool known = IsColor(word);

        // Keep these checks intact.
        Check.True(known);
    }
}
