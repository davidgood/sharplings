namespace csharplings._09_strings;

public class strings4
{
    // TODO: Choose Text or View for each value without converting it.
    static void Text(string s) => Console.WriteLine(s);
    static void View(ReadOnlySpan<char> s) => Console.WriteLine(s);

    public static void Main()
    {
        var s = "hello";
        Text(s);
        Text(s.AsSpan(1));
        View(s.ToUpperInvariant());
        Text("world".AsSpan());
        View(42.ToString());
    }
}
