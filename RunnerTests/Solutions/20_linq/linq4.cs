namespace sharplings._20_linq;

public class linq4
{
    static int Factorial(int n) => Enumerable.Range(1, n).Aggregate(1, (x, y) => x * y);

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(1, Factorial(0));
        Check.Equal(1, Factorial(1));
        Check.Equal(24, Factorial(4));
        Check.Equal(720, Factorial(6));
    }
}
