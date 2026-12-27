namespace csharplings._18_iterators;

public class iterators2
{
    // TODO: Capitalize only the first letter, then map and join the words.
    static string Capitalize(string s) => s;
    static string[] Map(string[] words) => words;
    static string Join(string[] words) => "";

    public static void Main()
    {
        string[] words = ["hello", "world"];

        // Keep these checks intact.
        if (!(Capitalize("") == "" && Capitalize("hI") == "HI"))
            throw new Exception("Check failed: Capitalize(\"\") == \"\" && Capitalize(\"hI\") == \"HI\"");
        if (!(Map(words).SequenceEqual(["Hello", "World"]) && Join(words) == "HelloWorld"))
            throw new Exception("Check failed: Map(words).SequenceEqual([\"Hello\", \"World\"]) && Join(words) == \"HelloWorld\"");
    }
}
