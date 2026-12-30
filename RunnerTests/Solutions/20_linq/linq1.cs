namespace sharplings._20_linq;

public class linq1
{
    public static void Main()
    {
        List<string> fruit = ["banana", "custard apple", "avocado", "peach", "raspberry"];
        var iterator = fruit.GetEnumerator();
        foreach (var expected in new[] { "banana", "custard apple", "avocado", "peach", "raspberry" })
            if (!iterator.MoveNext() || iterator.Current != expected) throw new Exception(expected);

        // Keep these checks intact.
        Check.True(!iterator.MoveNext());
    }
}
