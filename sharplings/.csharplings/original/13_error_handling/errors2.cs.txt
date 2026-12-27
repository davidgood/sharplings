namespace csharplings._13_error_handling;

public class errors2
{
    // TODO: Return null if the quantity cannot be parsed.
    static int? Cost(string quantity)
    {
        int n = int.Parse(quantity);
        return 5 * n + 1;
    }

    public static void Main()
    {


        // Keep these checks intact.
        if (!(Cost("34") == 171 && Cost("lots") == null))
            throw new Exception("Check failed: Cost(\"34\") == 171 && Cost(\"lots\") == null");
    }
}
