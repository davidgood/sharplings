namespace csharplings._04_primitive_types;

public class primitive_types4
{
    // TODO: Take a slice containing the middle three elements.
    public static void Main()
    {
        int[] a = [1, 2, 3, 4, 5];
        var slice = a[..];

        // Keep these checks intact.
        if (!(slice.SequenceEqual([2, 3, 4])))
            throw new Exception("Check failed: slice.SequenceEqual([2, 3, 4])");
    }
}
