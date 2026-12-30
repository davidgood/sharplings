namespace sharplings._15_exceptions;

public class exceptions2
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
        Check.Equal(171, Cost("34"));
        Check.Equal(null, Cost("lots"));
    }
}
