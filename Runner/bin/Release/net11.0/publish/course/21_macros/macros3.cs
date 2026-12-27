namespace csharplings._21_macros;

public class macros3
{
    // TODO: Call the helper without moving it out of Messages.
    static class Messages
    {
        public static void Announce() => Console.WriteLine("Hello!");
    }

    public static void Main()
    {
        Announce();
    }
}
