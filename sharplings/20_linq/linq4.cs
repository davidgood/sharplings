namespace sharplings._20_linq;

public class linq4
{
    // TODO: Compute factorial with a sequence reduction, including zero.
    static int Factorial(int n) => Enumerable.Range(1, n).Sum();

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(1, Factorial(0));
        Check.Equal(1, Factorial(1));
        Check.Equal(24, Factorial(4));
        Check.Equal(720, Factorial(6));
    }
}
