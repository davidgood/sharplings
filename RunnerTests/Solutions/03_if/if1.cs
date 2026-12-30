namespace sharplings._03_if;

public class if1
{
    static int Bigger(int a, int b)
    {
        if (a > b) return a;
        return b;
    }

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(10, Bigger(10, 8));
        Check.Equal(42, Bigger(32, 42));
        Check.Equal(42, Bigger(42, 42));
    }
}
