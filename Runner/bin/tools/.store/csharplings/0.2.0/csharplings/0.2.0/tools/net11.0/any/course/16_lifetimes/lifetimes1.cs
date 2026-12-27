namespace csharplings._16_lifetimes;

public class lifetimes1
{
    // TODO: Allow the method to return a view of either argument.
    static ReadOnlySpan<char> Longest(scoped ReadOnlySpan<char> a, ReadOnlySpan<char> b)
        => a.Length > b.Length ? a : b;

    public static void Main()
    {


        // Keep these checks intact.
        if (!(Longest("abcd", "123").SequenceEqual("abcd") && Longest("abc", "1234").SequenceEqual("1234")))
            throw new Exception("Check failed: Longest(\"abcd\", \"123\").SequenceEqual(\"abcd\") && Longest(\"abc\", \"1234\").SequenceEqual(\"1234\")");
    }
}
