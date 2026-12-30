namespace sharplings._06_lists;

public class lists1
{
    public static void Main()
    {
        int[] a = [10, 20, 30, 40];
        List<int> v = [.. a];

        // Keep these checks intact.
        Check.Sequence(a, v);
    }
}
