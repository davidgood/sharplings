namespace csharplings._14_generics;

public class generics2
{
    // TODO: Make Wrapper generic over its stored value.
    record Wrapper(int Value);

    public static void Main()
    {


        // Keep these checks intact.
        if (!(new Wrapper<int>(42).Value == 42 && new Wrapper<string>("Foo").Value == "Foo"))
            throw new Exception("Check failed: new Wrapper<int>(42).Value == 42 && new Wrapper<string>(\"Foo\").Value == \"Foo\"");
    }
}
