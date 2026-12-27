namespace csharplings._02_functions;

public class functions2
{
    // TODO: Supply the parameter type.
    static void CallMe(num)
    {
        for (int i = 0; i < num; i++)
            Console.WriteLine($"Ring! Call number {i + 1}");
    }

    public static void Main()
    {
        CallMe(3);
    }
}
