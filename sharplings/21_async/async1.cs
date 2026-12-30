namespace sharplings._21_async;

public class async1
{
    // TODO: Wait for the score without blocking.
    static async Task<int> FetchScore()
    {
        await Task.Delay(50); // Pretend to ask a server.
        return 42;
    }

    public static async Task Main()
    {
        int score = FetchScore();

        // Keep these checks intact.
        Check.Equal(42, score);
    }
}
