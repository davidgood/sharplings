namespace sharplings._18_tests;

public class tests2
{
    static int Power(int n) => 1 << n;
    static void Equal(int expected, int actual)
    {
        if (expected != actual) throw new Exception($"Expected {expected}, received {actual}");
    }

    public static void Main()
    {
        Equal(4, Power(2));
        Equal(8, Power(3));
        Equal(16, Power(4));
    }
}
