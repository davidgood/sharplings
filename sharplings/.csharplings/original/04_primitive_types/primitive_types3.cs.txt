namespace csharplings._04_primitive_types;

public class primitive_types3
{
    // TODO: Create an array with at least 100 elements.
    public static void Main()
    {
        int[] a = [];

        // Keep these checks intact.
        if (!(a.Length >= 100))
            throw new Exception("Check failed: a.Length >= 100");
    }
}
