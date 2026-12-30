namespace sharplings._07_references;

public class references4
{
    // TODO: Reorder the two updates to produce 42 followed by 13.
    public static void Main()
    {
        List<int> x = [];
        var y = x;
        y.Add(13);
        x.Add(42);

        // Keep these checks intact.
        Check.Sequence([42, 13], x);
    }
}
