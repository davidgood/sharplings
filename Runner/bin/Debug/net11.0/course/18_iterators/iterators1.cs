namespace csharplings._18_iterators;

public class iterators1
{
    // TODO: Create an enumerator and fill in the missing fruit names.
    public static void Main()
    {
        List<string> fruit = ["banana", "custard apple", "avocado", "peach", "raspberry"];
        var iterator = fruit;
        foreach (var expected in new[] { "banana", "?", "avocado", "?", "raspberry" })
            if (!iterator.MoveNext() || iterator.Current != expected) throw new Exception(expected);

        // Keep these checks intact.
        if (!(!iterator.MoveNext()))
            throw new Exception("Check failed: !iterator.MoveNext()");
    }
}
