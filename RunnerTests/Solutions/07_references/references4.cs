namespace sharplings._07_references;

public class references4
{
    public static void Main()
    {
        List<int> x = [];
        var y = x;
        x.Add(42);
        y.Add(13);

        // Keep these checks intact.
        Check.Sequence([42, 13], x);
    }
}
