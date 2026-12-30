namespace sharplings._21_async;

public class async4
{
    public static void Main()
    {
        int jobsDone = 0;
        Parallel.For(0, 1000, i =>
        {
            Interlocked.Increment(ref jobsDone);
        });

        // Keep these checks intact.
        Check.Equal(1000, jobsDone);
    }
}
