namespace csharplings._06_move_semantics;

public class move_semantics4
{
    // TODO: Reorder the two updates to produce 42 followed by 13.
    public static void Main()
    {
        List<int> x = [];
        var y = x;
        y.Add(13);
        x.Add(42);

        // Keep these checks intact.
        if (!(x.SequenceEqual([42, 13])))
            throw new Exception("Check failed: x.SequenceEqual([42, 13])");
    }
}
