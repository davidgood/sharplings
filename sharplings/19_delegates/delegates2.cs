namespace sharplings._19_delegates;

public class delegates2
{
    // TODO: Finish both lambdas so they double a number and test for an even number.
    public static void Main()
    {
        Func<int, int> twice = n => n;
        Func<int, bool> isEven = n => false;

        // Keep these checks intact.
        Check.Equal(10, twice(5));
        Check.True(isEven(4));
        Check.True(!isEven(7));
    }
}
