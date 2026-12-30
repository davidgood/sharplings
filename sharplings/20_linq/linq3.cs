namespace sharplings._20_linq;

public class linq3
{
    // TODO: Capitalize only the first letter, then map and join the words.
    static string Capitalize(string s) => s;
    static string[] Map(string[] words) => words;
    static string Join(string[] words) => "";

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
