namespace sharplings._22_warnings;

public class warnings1
{
    // TODO: Remove the unused approximation and calculate with the standard constant.
    public static void Main()
    {
        double pi = 3.14;
        double radius = 5;
        double area = 3.14 * radius * radius;

        // Keep these checks intact.
        Check.True(Math.Abs(area - 78.53981634) < 0.000001);
    }
}
