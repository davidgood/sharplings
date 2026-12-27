namespace csharplings._17_tests;

public class tests1
{
    // TODO: Test a positive even, negative even, and odd number.
    static bool IsEven(int n) => n % 2 == 0;
    static void Assert(bool value)
    {
        if (!value) throw new Exception("Assertion failed");
    }

    public static void Main()
    {
        Assert(false);
        Assert(false);
        Assert(false);
    }
}
