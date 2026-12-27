namespace csharplings._21_macros;

public class macros1
{
    // TODO: Invoke the delegate.
    public static void Main()
    {
        Action announce = () => Console.WriteLine("Hello!");
        announce;
    }
}
