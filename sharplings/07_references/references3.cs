namespace sharplings._07_references;

public class references3
{
    // TODO: Make the reassignment visible to the caller.
    static void Fill(List<int> xs) => xs = [.. xs, 88];

    public static void Main()
    {
        List<int> original = [22, 44, 66];
        Fill(original);

        // Keep these checks intact.
        Check.Sequence([22, 44, 66, 88], original);
    }
}
