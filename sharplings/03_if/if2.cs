namespace sharplings._03_if;

public class if2
{
    // TODO: Read the checks and fix both branches.
    static string FooIfFizz(string word)
    {
        if (word == "fizz") return "foo";
        if (word == "fuzz") return 1;
        return "foo";
    }

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal("foo", FooIfFizz("fizz"));
        Check.Equal("bar", FooIfFizz("fuzz"));
        Check.Equal("baz", FooIfFizz("other"));
    }
}
