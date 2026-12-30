namespace sharplings._03_if;

public class if2
{
    static string FooIfFizz(string word)
    {
        if (word == "fizz") return "foo";
        if (word == "fuzz") return "bar";
        return "baz";
    }

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal("foo", FooIfFizz("fizz"));
        Check.Equal("bar", FooIfFizz("fuzz"));
        Check.Equal("baz", FooIfFizz("other"));
    }
}
