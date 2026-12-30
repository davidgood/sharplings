namespace sharplings._05_loops;

public class loops4
{
    // TODO: Skip negative numbers. Stop completely at the first zero.
    static int Sum(int[] numbers)
    {
        int total = 0;
        foreach (int n in numbers)
        {
            // Add the two conditions here.
            total += n;
        }
        return total;
    }

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(6, Sum([1, 2, 3]));
        Check.Equal(4, Sum([1, -5, 3]));
        Check.Equal(3, Sum([1, 2, 0, 100]));
    }
}
