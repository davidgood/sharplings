namespace sharplings._15_exceptions;

public class exceptions1
{
    // TODO: Handle a malformed quantity in Main by printing Invalid quantity.
    static int Cost(string s) => 5 * int.Parse(s) + 1;

    public static void Main()
    {
        Console.WriteLine(Cost("many"));
    }
}
