namespace sharplings._21_async;

public class async4
{
    // TODO: Increment the shared counter atomically once per job.
    public static void Main()
    {
        int jobsDone = 0;
        Parallel.For(0, 1000, i =>
        {
            // Count this job safely.
        });

        // Keep these checks intact.
        Check.Equal(1000, jobsDone);
    }
}
