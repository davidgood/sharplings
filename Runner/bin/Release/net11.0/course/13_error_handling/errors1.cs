namespace csharplings._13_error_handling;

public class errors1
{
    // TODO: Return a message or a specific error for an empty name.
    static (string? Text, string? Error) Tag(string name) =>
        name.Length == 0 ? (null, null) : ($"Hi! My name is {name}", null);

    public static void Main()
    {


        // Keep these checks intact.
        if (!(Tag("Beyoncé") == ("Hi! My name is Beyoncé", null) && Tag("") == (null, "Empty name")))
            throw new Exception("Check failed: Tag(\"Beyoncé\") == (\"Hi! My name is Beyoncé\", null) && Tag(\"\") == (null, \"Empty name\")");
    }
}
