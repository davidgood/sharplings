namespace csharplings._09_strings;

public class strings1
{
    // TODO: Return a string without changing the method signature.
    static string Favorite()
    {
        char[] letters = ['b', 'l', 'u', 'e'];
        return letters;
    }

    public static void Main()
    {


        // Keep these checks intact.
        if (!(Favorite() == "blue"))
            throw new Exception("Check failed: Favorite() == \"blue\"");
    }
}
