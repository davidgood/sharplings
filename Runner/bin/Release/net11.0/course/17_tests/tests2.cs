namespace csharplings._17_tests;

public class tests2
{
    // TODO: Supply expected values for three powers of two.
    static int Power(int n) => 1 << n;
    static void Equal(int expected, int actual)
    {
        if (expected != actual) throw new Exception($"Expected {expected}, received {actual}");
    }

    public static void Main()
    {
        Equal(0, Power(2));
        Equal(0, Power(3));
        Equal(0, Power(4));
    }
}
