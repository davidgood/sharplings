namespace csharplings._02_functions;

public class functions3
{
    // TODO: Make the phone ring eight times.
    static void CallMe(int num)
    {
        for (int i = 0; i < num; i++)
            Console.WriteLine($"Ring! Call number {i + 1}");
    }

    public static void Main()
    {
        CallMe();
    }
}
