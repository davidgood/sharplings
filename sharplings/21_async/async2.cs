namespace sharplings._21_async;

public class async2
{
    // TODO: Start all five downloads first, then wait for them together.
    static async Task<int> Download(int n)
    {
        await Task.Delay(300);
        return n * 10;
    }

    public static async Task Main()
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        int[] ids = [1, 2, 3, 4, 5];
        int[] results = new int[5];
        for (int i = 0; i < ids.Length; i++)
            results[i] = await Download(ids[i]);

        // Keep these checks intact.
        Check.Sequence([10, 20, 30, 40, 50], results);
        Check.True(watch.ElapsedMilliseconds < 1200);
    }
}
