namespace sharplings._22_warnings;

public class warnings1
{
    public static void Main()
    {
        double radius = 5;
        double area = Math.PI * radius * radius;

        // Keep these checks intact.
        Check.True(Math.Abs(area - 78.53981634) < 0.000001);
    }
}
