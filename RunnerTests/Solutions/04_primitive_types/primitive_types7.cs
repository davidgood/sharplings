namespace sharplings._04_primitive_types;

public class primitive_types7
{
    static double Average(int[] values) => (double)values.Sum() / values.Length;

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(1.5, Average([1, 2]));
        Check.Equal(14.0 / 3, Average([1, 4, 9]));
    }
}
