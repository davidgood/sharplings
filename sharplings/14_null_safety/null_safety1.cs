namespace sharplings._14_null_safety;

public class null_safety1
{
    // TODO: Return 5 before 22:00, 0 at 22 or 23, and null outside 0–23.
    static int? Scoops(int hour) => null;

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(5, Scoops(0));
        Check.Equal(5, Scoops(21));
        Check.Equal(0, Scoops(22));
        Check.Equal(0, Scoops(23));
        Check.Equal(null, Scoops(24));
    }
}
