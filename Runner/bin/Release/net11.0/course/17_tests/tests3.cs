namespace csharplings._17_tests;

public class tests3
{
    // TODO: Check both dimensions and test negative width and height separately.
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
        if (true) throw new Exception("Wrong size");
        ExpectFailure(10, 10);
        ExpectFailure(10, 10);
    }
}
