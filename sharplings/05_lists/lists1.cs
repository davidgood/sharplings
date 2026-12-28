namespace sharplings._05_vecs;

public class lists1
{
    // TODO: Copy the array values into a List<int>.
    public static void Main()
    {
        int[] a = [10, 20, 30, 40];
        List<int> v = [];

        // Keep these checks intact.
        if (!(v.SequenceEqual(a)))
            throw new Exception("Check failed: v.SequenceEqual(a)");
    }
}
