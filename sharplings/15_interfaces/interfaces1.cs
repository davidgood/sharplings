namespace sharplings._15_traits;

public class Interfaces1
{
    // TODO: Implement AppendBar for strings.
    static string AppendBar(string value) => value;

    public static void Main()
    {


        // Keep these checks intact.
        if (!(AppendBar("Foo") == "FooBar" && AppendBar(AppendBar("")) == "BarBar"))
            throw new Exception("Check failed: AppendBar(\"Foo\") == \"FooBar\" && AppendBar(AppendBar(\"\")) == \"BarBar\"");
    }
}
