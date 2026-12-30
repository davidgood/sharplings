namespace sharplings._15_exceptions;

public class exceptions4
{
    static string Describe(string text)
    {
        try
        {
            return $"Got {int.Parse(text)}";
        }
        catch (OverflowException)
        {
            return "Too large";
        }
        catch (FormatException)
        {
            return "Not a number";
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
