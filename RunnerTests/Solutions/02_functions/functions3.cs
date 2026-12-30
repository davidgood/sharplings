namespace sharplings._02_functions;

public class functions3
{
    static void CallMe(int num)
    {
        for (int i = 0; i < num; i++)
            Console.WriteLine($"Ring! Call number {i + 1}");
    }

    public static void Main()
    {
        CallMe(8);
    }
}
