namespace csharplings._09_strings;

public class strings3
{
    // TODO: Trim both ends, append a greeting, and replace every cars with balloons.
    static string TrimMe(string s) => s;
    static string ComposeMe(string s) => s;
    static string ReplaceMe(string s) => s;

    public static void Main()
    {


        // Keep these checks intact.
        if (!(TrimMe("  Hola! ") == "Hola!"))
            throw new Exception("Check failed: TrimMe(\"  Hola! \") == \"Hola!\"");
        if (!(ComposeMe("Hello") == "Hello world!"))
            throw new Exception("Check failed: ComposeMe(\"Hello\") == \"Hello world!\"");
        if (!(ReplaceMe("cars and cars") == "balloons and balloons"))
            throw new Exception("Check failed: ReplaceMe(\"cars and cars\") == \"balloons and balloons\"");
    }
}
