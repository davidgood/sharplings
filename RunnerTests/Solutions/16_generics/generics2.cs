namespace sharplings._16_generics;

public class generics2
{
    record Wrapper<T>(T Value);

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(42, new Wrapper<int>(42).Value);
        Check.Equal("Foo", new Wrapper<string>("Foo").Value);
    }
}
