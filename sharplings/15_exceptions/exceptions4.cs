namespace sharplings._15_exceptions;

public class exceptions4
{
    // TODO: Report text that isn't a number and numbers that are too large separately.
    static string Describe(string text)
    {
        try
        {
            return $"Got {int.Parse(text)}";
        }
        catch (Exception)
        {
            return "Something went wrong";
        }
    }

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal("Got 42", Describe("42"));
        Check.Equal("Not a number", Describe("abc"));
        Check.Equal("Too large", Describe("99999999999"));
    }
}
