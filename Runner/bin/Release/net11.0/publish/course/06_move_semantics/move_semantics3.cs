namespace csharplings._06_move_semantics;

public class move_semantics3
{
    // TODO: Make the reassignment visible to the caller.
    static void Fill(List<int> xs) => xs = [.. xs, 88];

    public static void Main()
    {
        List<int> original = [22, 44, 66];
        Fill(original);

        // Keep these checks intact.
        if (!(original.SequenceEqual([22, 44, 66, 88])))
            throw new Exception("Check failed: original.SequenceEqual([22, 44, 66, 88])");
    }
}
