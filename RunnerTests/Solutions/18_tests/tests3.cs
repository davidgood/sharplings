namespace sharplings._18_tests;

public class tests3
{
    static (int Width, int Height) Rectangle(int w, int h)
    {
        if (w <= 0 || h <= 0) throw new ArgumentOutOfRangeException();
        return (w, h);
    }

    static void ExpectFailure(int w, int h)
    {
        try { Rectangle(w, h); }
        catch (ArgumentOutOfRangeException) { return; }
        throw new Exception("Expected an invalid dimension");
    }

    public static void Main()
    {
        var rect = Rectangle(10, 20);
        if (rect.Width != 10 || rect.Height != 20) throw new Exception("Wrong size");
        ExpectFailure(-10, 10);
        ExpectFailure(10, -10);
    }
}
