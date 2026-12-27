namespace csharplings._06_move_semantics;

public class move_semantics5
{
    // TODO: Fix the argument modifiers so only Upper can replace data.
    static char Last(string data) => data[^1];
    static void Upper(ref string data) => data = data.ToUpperInvariant();

    public static void Main()
    {
        string data = "C# is great!";
        char last = Last(ref data);
        Upper(data);

        // Keep these checks intact.
        if (!(last == '!' && data == "C# IS GREAT!"))
            throw new Exception("Check failed: last == '!' && data == \"C# IS GREAT!\"");
    }
}
