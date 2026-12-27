namespace csharplings._22_clippy;

public class clippy3
{
    // TODO: Fix the nullable warning, missing separator, and incorrect swap.
    public static void Main()
    {
        int? value = null;
        if (value is null) Console.WriteLine(value.Value);
        int[] numbers = [-1, -2, -3 -4, -5, -6];
        int a = 45, b = 66;
        a = b;
        b = a;

        // Keep these checks intact.
        if (!(numbers.Length == 6 && a == 66 && b == 45))
            throw new Exception("Check failed: numbers.Length == 6 && a == 66 && b == 45");
    }
}
