namespace sharplings._07_references;

public class references1
{
    static List<int> Fill(List<int> values)
    {
        values.Add(88);
        return values;
    }

    public static void Main()
    {
        List<int> original = [22, 44, 66];
        var filled = Fill(original);

        // Keep these checks intact.
        Check.Sequence([22, 44, 66, 88], filled);
    }
}
