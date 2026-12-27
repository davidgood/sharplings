namespace csharplings._23_conversions;

public class using_as
{
    // TODO: Convert before dividing to keep the fractional part.
    static double Average(int[] values) => values.Sum() / values.Length;

    public static void Main()
    {


        // Keep these checks intact.
        if (!(Average([1, 2]) == 1.5 && Average([1, 4, 9]) == 14.0 / 3))
            throw new Exception("Check failed: Average([1, 2]) == 1.5 && Average([1, 4, 9]) == 14.0 / 3");
    }
}
