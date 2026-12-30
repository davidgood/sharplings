namespace sharplings._11_strings;

public class strings1
{
    static string Favorite()
    {
        char[] letters = ['b', 'l', 'u', 'e'];
        return new string(letters);
    }

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal("blue", Favorite());
    }
}
