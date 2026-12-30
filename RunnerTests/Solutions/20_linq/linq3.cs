namespace sharplings._20_linq;

public class linq3
{
    static string Capitalize(string s) => s == "" ? "" : char.ToUpperInvariant(s[0]) + s[1..];
    static string[] Map(string[] words) => words.Select(Capitalize).ToArray();
    static string Join(string[] words) => string.Concat(Map(words));

    public static void Main()
    {
        string[] words = ["hello", "world"];

        // Keep these checks intact.
        Check.Equal("", Capitalize(""));
        Check.Equal("HI", Capitalize("hI"));
        Check.Sequence(["Hello", "World"], Map(words));
        Check.Equal("HelloWorld", Join(words));
    }
}
