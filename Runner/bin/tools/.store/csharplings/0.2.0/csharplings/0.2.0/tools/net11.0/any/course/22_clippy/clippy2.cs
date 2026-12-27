namespace csharplings._22_clippy;

public class clippy2
{
    // TODO: Only add a value when one is present.
    static int? GetBonus() => 12;

    public static void Main()
    {
        int result = 42;
        int? bonus = GetBonus();
        result += bonus.Value;

        // Keep these checks intact.
        if (!(result == 54))
            throw new Exception("Check failed: result == 54");
    }
}
