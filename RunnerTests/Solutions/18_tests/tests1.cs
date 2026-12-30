namespace sharplings._18_tests;

public class tests1
{
    static bool IsEven(int n) => n % 2 == 0;
    static void Assert(bool value)
    {
        if (!value) throw new Exception("Assertion failed");
    }

    public static void Main()
    {
        Assert(IsEven(4));
        Assert(IsEven(-4));
        Assert(!IsEven(5));
    }
}
