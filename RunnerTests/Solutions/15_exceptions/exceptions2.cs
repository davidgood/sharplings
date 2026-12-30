namespace sharplings._15_exceptions;

public class exceptions2
{
    static int? Cost(string quantity)
    {
        if (!int.TryParse(quantity, out int n)) return null;
        return 5 * n + 1;
    }

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(171, Cost("34"));
        Check.Equal(null, Cost("lots"));
    }
}
