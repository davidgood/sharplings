namespace csharplings._18_iterators;

public class iterators4
{
    // TODO: Compute factorial with a sequence reduction, including zero.
    static int Factorial(int n) => Enumerable.Range(1, n).Sum();

    public static void Main()
    {


        // Keep these checks intact.
        if (!(Factorial(0) == 1 && Factorial(1) == 1 && Factorial(4) == 24 && Factorial(6) == 720))
            throw new Exception("Check failed: Factorial(0) == 1 && Factorial(1) == 1 && Factorial(4) == 24 && Factorial(6) == 720");
    }
}
