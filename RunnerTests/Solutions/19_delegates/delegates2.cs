namespace sharplings._19_delegates;

public class delegates2
{
    public static void Main()
    {
        Func<int, int> twice = n => n * 2;
        Func<int, bool> isEven = n => n % 2 == 0;

        // Keep these checks intact.
        Check.Equal(10, twice(5));
        Check.True(isEven(4));
        Check.True(!isEven(7));
    }
}
