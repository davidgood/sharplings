namespace sharplings._15_traits;

public class Interfaces5
{
    // TODO: Require both interfaces on the type parameter.
    interface IFirst { bool First() => true; }
    interface ISecond { bool Second() => true; }
    class Both : IFirst, ISecond { }
    static bool Check<T>(T item) where T : IFirst => item.First() && item.Second();

    public static void Main()
    {


        // Keep these checks intact.
        if (!(Check(new Both())))
            throw new Exception("Check failed: Check(new Both())");
    }
}
