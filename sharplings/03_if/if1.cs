namespace sharplings._03_if;

public class if1
{
    // TODO: Return the larger value, including ties.
    static int Bigger(int a, int b)
    {
        throw new NotImplementedException();
    }

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(10, Bigger(10, 8));
        Check.Equal(42, Bigger(32, 42));
        Check.Equal(42, Bigger(42, 42));
    }
}
