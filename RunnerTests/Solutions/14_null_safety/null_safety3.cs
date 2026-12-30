namespace sharplings._14_null_safety;

public class null_safety3
{
    static string Greet(string? name) => $"Hello, {name ?? "friend"}!";

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal("Hello, Ada!", Greet("Ada"));
        Check.Equal("Hello, friend!", Greet(null));
    }
}
