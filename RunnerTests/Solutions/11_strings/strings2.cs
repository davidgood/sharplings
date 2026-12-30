namespace sharplings._11_strings;

public class strings2
{
    static string TrimMe(string s) => s.Trim();
    static string ComposeMe(string s) => $"{s} world!";
    static string ReplaceMe(string s) => s.Replace("cars", "balloons");

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal("Hola!", TrimMe("  Hola! "));
        Check.Equal("Hello world!", ComposeMe("Hello"));
        Check.Equal("balloons and balloons", ReplaceMe("cars and cars"));
    }
}
