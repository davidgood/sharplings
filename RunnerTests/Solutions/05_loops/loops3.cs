namespace sharplings._05_loops;

public class loops3
{
    static int CountPassing(int[] scores)
    {
        int passed = 0;
        foreach (int score in scores)
        {
            if (score >= 50) passed++;
        }

        return passed;
    }

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(3, CountPassing([90, 50, 49, 12, 77]));
        Check.Equal(0, CountPassing([]));
    }
}
