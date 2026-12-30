namespace sharplings._07_references;

public class references2
{
    // TODO: Change the assignment so the original stays intact.
    public static void Main()
    {
        List<int> original = [22, 44, 66];
        List<int> filled = original;
        filled.Add(88);

        // Keep these checks intact.
        Check.Sequence([22, 44, 66, 88], filled);
        Check.Equal(3, original.Count);
    }
}
