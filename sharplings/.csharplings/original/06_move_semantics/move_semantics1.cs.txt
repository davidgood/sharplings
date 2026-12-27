namespace csharplings._06_move_semantics;

public class move_semantics1
{
    // TODO: Allow Fill to append to its input.
    static List<int> Fill(IReadOnlyList<int> values)
    {
        values.Add(88);
        return values;
    }

    public static void Main()
    {
        List<int> original = [22, 44, 66];
        var filled = Fill(original);

        // Keep these checks intact.
        if (!(filled.SequenceEqual([22, 44, 66, 88])))
            throw new Exception("Check failed: filled.SequenceEqual([22, 44, 66, 88])");
    }
}
