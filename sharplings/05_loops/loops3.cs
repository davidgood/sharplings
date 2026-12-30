namespace sharplings._05_loops;

public class loops3
{
    // TODO: Use foreach to count the scores that are 50 or higher.
    static int CountPassing(int[] scores)
    {
        int passed = 0;

        return passed;
    }

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(3, CountPassing([90, 50, 49, 12, 77]));
        Check.Equal(0, CountPassing([]));
    }
}
