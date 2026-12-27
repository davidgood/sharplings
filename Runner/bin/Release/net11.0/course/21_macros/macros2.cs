namespace csharplings._21_macros;

public class macros2
{
    // TODO: Move the declaration before the first call.
    public static void Main()
    {
        announce();
        Action announce = () => Console.WriteLine("Hello!");
    }
}
