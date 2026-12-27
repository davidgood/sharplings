namespace csharplings._03_if;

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
        if (!(Bigger(10, 8) == 10 && Bigger(32, 42) == 42 && Bigger(42, 42) == 42))
            throw new Exception("Check failed: Bigger(10, 8) == 10 && Bigger(32, 42) == 42 && Bigger(42, 42) == 42");
    }
}
