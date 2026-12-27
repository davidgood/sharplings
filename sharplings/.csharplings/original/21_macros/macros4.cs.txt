namespace csharplings._21_macros;

public class macros4
{
    // TODO: Repair the two overloads by adding one punctuation mark.
    static void Announce() => Console.WriteLine("Hello!")
    static void Announce(int value) => Console.WriteLine($"Value: {value}");

    public static void Main()
    {
        Announce();
        Announce(7777);
    }
}
