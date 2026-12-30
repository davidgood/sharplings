namespace sharplings._05_loops;

public class loops4
{
    static int Sum(int[] numbers)
    {
        int total = 0;
        foreach (int n in numbers)
        {
            if (n < 0) continue;
            if (n == 0) break;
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
