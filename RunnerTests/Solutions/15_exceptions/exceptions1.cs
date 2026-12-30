namespace sharplings._15_exceptions;

public class exceptions1
{
    static int Cost(string s) => 5 * int.Parse(s) + 1;

    public static void Main()
    {
        try
        {
            Console.WriteLine(Cost("many"));
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid quantity");
        }
    }
}
