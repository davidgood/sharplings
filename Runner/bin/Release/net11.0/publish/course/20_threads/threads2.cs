namespace csharplings._20_threads;

public class threads2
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
        if (!(jobsDone == 1000))
            throw new Exception("Check failed: jobsDone == 1000");
    }
}
