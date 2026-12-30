namespace sharplings._05_loops;

public class loops2
{
    // TODO: This loop never ends. Halve n on every round and count the rounds.
    static int CountHalvings(int n)
    {
        int rounds = 0;
        while (n > 1)
        {
            rounds++;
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
