namespace sharplings._24_spans;

public class spans2
{
    static void Text(string s) => Console.WriteLine(s);
    static void View(ReadOnlySpan<char> s) => Console.WriteLine(s);

    public static void Main()
    {
        var s = "hello";
        Text(s);
        View(s.AsSpan(1));
        View(s.ToUpperInvariant());
        View("world".AsSpan());
        View(42.ToString());
    }
}
