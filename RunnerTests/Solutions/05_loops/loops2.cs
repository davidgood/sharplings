namespace sharplings._05_loops;

public class loops2
{
    static int CountHalvings(int n)
    {
        int rounds = 0;
        while (n > 1)
        {
            rounds++;
            n /= 2;
        }
        return rounds;
    }

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(0, CountHalvings(1));
        Check.Equal(1, CountHalvings(2));
        Check.Equal(5, CountHalvings(32));
    }
}
