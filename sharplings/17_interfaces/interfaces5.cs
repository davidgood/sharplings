namespace sharplings._17_interfaces;

public class interfaces5
{
    // TODO: Require both interfaces on the type parameter.
    interface IFirst { bool First() => true; }
    interface ISecond { bool Second() => true; }
    class Both : IFirst, ISecond { }
    static bool HasBoth<T>(T item) where T : IFirst => item.First() && item.Second();

    public static void Main()
    {
        // Keep these checks intact.
        Check.True(HasBoth(new Both()));
    }
}
