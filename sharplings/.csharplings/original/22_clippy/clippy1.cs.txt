namespace csharplings._22_clippy;

public class clippy1
{
    // TODO: Remove the unused approximation and calculate with the standard constant.
    public static void Main()
    {
        double pi = 3.14;
        double radius = 5;
        double area = 3.14 * radius * radius;

        // Keep these checks intact.
        if (!(Math.Abs(area - 78.53981634) < 0.000001))
            throw new Exception("Check failed: Math.Abs(area - 78.53981634) < 0.000001");
    }
}
