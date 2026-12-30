namespace sharplings._05_loops;

public class loops1
{
    // TODO: Add every number from 1 up to and including n.
    static int SumTo(int n)
    {
        int total = 0;
        for (int i = 1; i < n; i++)
        {
            total = i;
        }
        return total;
    }

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(1, SumTo(1));
        Check.Equal(15, SumTo(5));
        Check.Equal(5050, SumTo(100));
    }
}
