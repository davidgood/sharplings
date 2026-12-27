namespace csharplings._16_lifetimes;

public class lifetimes2
{
    // TODO: Move the declaration so the value is in scope when printed.
    public static void Main()
    {
        
        {
            string longer = "long text";
            Console.WriteLine(longer.Length);
        }
        Console.WriteLine(longer);
    }
}
