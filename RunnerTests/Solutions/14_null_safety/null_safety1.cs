namespace sharplings._14_null_safety;

public class null_safety1
{
    static int? Scoops(int hour) => hour is < 0 or > 23 ? null : hour < 22 ? 5 : 0;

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
