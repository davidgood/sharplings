namespace sharplings._22_warnings;

public class warnings2
{
    // TODO: Only add a value when one is present.
    static int? GetBonus() => 12;

    public static void Main()
    {
        int result = 42;
        int? bonus = GetBonus();
        result += bonus.Value;

        // Keep these checks intact.
        Check.Equal(54, result);
    }
}
