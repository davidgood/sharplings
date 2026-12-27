namespace csharplings._13_error_handling;

public class errors6
{
    // TODO: Map parse failures separately from invalid numeric values.
    enum Error { Parse, Zero, Negative }
    static Error? Parse(string s)
    {
        int.TryParse(s, out int n);
        return n < 0 ? Error.Negative : n == 0 ? Error.Zero : null;
    }

    public static void Main()
    {


        // Keep these checks intact.
        if (!(Parse("abc") == Error.Parse && Parse("0") == Error.Zero && Parse("-2") == Error.Negative && Parse("5") == null))
            throw new Exception("Check failed: Parse(\"abc\") == Error.Parse && Parse(\"0\") == Error.Zero && Parse(\"-2\") == Error.Negative && Parse(\"5\") == null");
    }
}
