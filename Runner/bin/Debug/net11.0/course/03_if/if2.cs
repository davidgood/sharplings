namespace csharplings._03_if;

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
        if (!(FooIfFizz("fizz") == "foo" && FooIfFizz("fuzz") == "bar" && FooIfFizz("other") == "baz"))
            throw new Exception("Check failed: FooIfFizz(\"fizz\") == \"foo\" && FooIfFizz(\"fuzz\") == \"bar\" && FooIfFizz(\"other\") == \"baz\"");
    }
}
