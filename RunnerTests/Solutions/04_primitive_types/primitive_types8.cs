namespace sharplings._04_primitive_types;

public class primitive_types8
{
    public static void Main()
    {
        decimal apple = 0.1m;
        decimal pear = 0.2m;

        // Keep these checks intact.
        Check.True(apple + pear == 0.3m);
    }
}
