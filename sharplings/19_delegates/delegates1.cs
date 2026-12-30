namespace sharplings._19_delegates;

public class delegates1
{
    // TODO: Invoke the delegate.
    public static void Main()
    {
        Action announce = () => Console.WriteLine("Hello!");
        announce;
    }
}
