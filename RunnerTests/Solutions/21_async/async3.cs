namespace sharplings._21_async;

public class async3
{
    static async Task<string> Download()
    {
        await Task.Delay(50);
        throw new InvalidOperationException("No connection");
    }

    static async Task<string> LoadPage()
    {
        try
        {
            return await Download();
        }
        catch (InvalidOperationException)
        {
            return "offline";
        }
    }

    public static async Task Main()
    {
        // Keep these checks intact.
        Check.Equal("offline", await LoadPage());
    }
}
