namespace sharplings._11_strings;

public class strings2
{
    // TODO: Trim both ends, append a greeting, and replace every cars with balloons.
    static string TrimMe(string s) => s;
    static string ComposeMe(string s) => s;
    static string ReplaceMe(string s) => s;

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal("Hola!", TrimMe("  Hola! "));
        Check.Equal("Hello world!", ComposeMe("Hello"));
        Check.Equal("balloons and balloons", ReplaceMe("cars and cars"));
    }
}
