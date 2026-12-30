namespace sharplings._07_references;

public class references5
{
    static char Last(string data) => data[^1];
    static void Upper(ref string data) => data = data.ToUpperInvariant();

    public static void Main()
    {
        string data = "C# is great!";
        char last = Last(data);
        Upper(ref data);

        // Keep these checks intact.
        Check.Equal('!', last);
        Check.Equal("C# IS GREAT!", data);
    }
}
