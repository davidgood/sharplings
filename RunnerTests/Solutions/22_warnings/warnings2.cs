namespace sharplings._22_warnings;

public class warnings2
{
    static int? GetBonus() => 12;

    public static void Main()
    {
        int result = 42;
        int? bonus = GetBonus();
        if (bonus is int b) result += b;

        // Keep these checks intact.
        Check.Equal(54, result);
    }
}
