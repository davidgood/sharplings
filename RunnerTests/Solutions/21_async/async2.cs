namespace sharplings._21_async;

public class async2
{
    static async Task<int> Download(int n)
    {
        await Task.Delay(300);
        return n * 10;
    }

    public static async Task Main()
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        int[] ids = [1, 2, 3, 4, 5];
        int[] results = await Task.WhenAll(ids.Select(Download));

        // Keep these checks intact.
        Check.Sequence([10, 20, 30, 40, 50], results);
        Check.True(watch.ElapsedMilliseconds < 1200);
    }
}
