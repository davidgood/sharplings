namespace sharplings._17_interfaces;

public class interfaces5
{
    interface IFirst { bool First() => true; }
    interface ISecond { bool Second() => true; }
    class Both : IFirst, ISecond { }
    static bool HasBoth<T>(T item) where T : IFirst, ISecond => item.First() && item.Second();

    public static void Main()
    {
        // Keep these checks intact.
        Check.True(HasBoth(new Both()));
    }
}
