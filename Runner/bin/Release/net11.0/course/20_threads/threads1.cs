namespace csharplings._20_threads;

public class threads1
{
    // TODO: Wait for every task and collect its elapsed time.
    public static void Main()
    {
        var jobs = Enumerable.Range(0, 10).Select(i => Task.Run(() =>
        {
            var timer = System.Diagnostics.Stopwatch.StartNew();
            Thread.Sleep(250);
            return timer.ElapsedMilliseconds;
        })).ToArray();
        List<long> times = [];
        foreach (var job in jobs)
        {
            // Collect the elapsed time.
        }

        // Keep these checks intact.
        if (!(times.Count == 10 && jobs.All(job => job.IsCompletedSuccessfully) && times.SequenceEqual(jobs.Select(job => job.Result))))
            throw new Exception("Check failed: times.Count == 10 && jobs.All(job => job.IsCompletedSuccessfully) && times.SequenceEqual(jobs.Select(job => job.Result))");
    }
}
