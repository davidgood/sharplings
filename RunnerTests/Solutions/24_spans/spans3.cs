namespace sharplings._24_spans;

public class spans3
{
    static ReadOnlySpan<char> Longest(ReadOnlySpan<char> a, ReadOnlySpan<char> b)
        => a.Length > b.Length ? a : b;

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal("abcd", Longest("abcd", "123").ToString());
        Check.Equal("1234", Longest("abc", "1234").ToString());
    }
}
