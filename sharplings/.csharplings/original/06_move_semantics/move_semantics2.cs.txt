namespace csharplings._06_move_semantics;

public class move_semantics2
{
    // TODO: Change the assignment so the original stays intact.
    public static void Main()
    {
        List<int> original = [22, 44, 66];
        List<int> filled = original;
        filled.Add(88);

        // Keep these checks intact.
        if (!(filled.SequenceEqual([22, 44, 66, 88]) && original.Count == 3))
            throw new Exception("Check failed: filled.SequenceEqual([22, 44, 66, 88]) && original.Count == 3");
    }
}
