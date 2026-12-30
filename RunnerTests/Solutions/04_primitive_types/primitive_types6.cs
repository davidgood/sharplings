namespace sharplings._04_primitive_types;

public class primitive_types6
{
    public static void Main()
    {
        var numbers = (1, 2, 3);
        int second = numbers.Item2;

        // Keep these checks intact.
        Check.Equal(2, second);
    }
}
