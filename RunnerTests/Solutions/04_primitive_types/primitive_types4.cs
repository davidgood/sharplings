namespace sharplings._04_primitive_types;

public class primitive_types4
{
    public static void Main()
    {
        int[] a = [1, 2, 3, 4, 5];
        var slice = a[1..4];

        // Keep these checks intact.
        Check.Sequence([2, 3, 4], slice);
    }
}
