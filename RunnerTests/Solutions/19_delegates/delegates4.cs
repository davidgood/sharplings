namespace sharplings._19_delegates;

public class delegates4
{
    static Func<int> MakeCounter()
    {
        int count = 0;
        return () => ++count;
    }

    public static void Main()
    {
        var first = MakeCounter();
        var second = MakeCounter();

        // Keep these checks intact.
        Check.Equal(1, first());
        Check.Equal(2, first());
        Check.Equal(1, second());
    }
}
