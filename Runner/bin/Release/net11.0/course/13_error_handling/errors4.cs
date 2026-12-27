namespace csharplings._13_error_handling;

public class errors4
{
    // TODO: Distinguish negative values, zero, and positive integers.
    enum Error { Negative, Zero }
    static Error? Validate(int n) => null;

    public static void Main()
    {


        // Keep these checks intact.
        if (!(Validate(-1) == Error.Negative && Validate(0) == Error.Zero && Validate(8) == null))
            throw new Exception("Check failed: Validate(-1) == Error.Negative && Validate(0) == Error.Zero && Validate(8) == null");
    }
}
