namespace csharplings._13_error_handling;

public class errors5
{
    // TODO: Choose a common return type for parsing and domain errors.
    static FormatException? Failure(string text)
    {
        if (!int.TryParse(text, out int n)) return new FormatException();
        if (n <= 0) return new ArgumentOutOfRangeException();
        return null;
    }

    public static void Main()
    {


        // Keep these checks intact.
        if (!(Failure("x") is FormatException && Failure("-1") is ArgumentOutOfRangeException && Failure("4") == null))
            throw new Exception("Check failed: Failure(\"x\") is FormatException && Failure(\"-1\") is ArgumentOutOfRangeException && Failure(\"4\") == null");
    }
}
