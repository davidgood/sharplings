namespace sharplings._21_async;

public class async3
{
    // TODO: Return "offline" when the download fails.
    static async Task<string> Download()
    {
        await Task.Delay(50);
        throw new InvalidOperationException("No connection");
    }

    static Task<string> LoadPage()
    {
        try
        {
            return Download();
        }
        catch (InvalidOperationException)
        {
            return Task.FromResult("offline");
        }
    }

    public static async Task Main()
    {
        // Keep these checks intact.
        Check.Equal("offline", await LoadPage());
    }
}
