namespace sharplings._04_primitive_types;

public class primitive_types8
{
    // TODO: Store both prices as decimal so they can be added exactly.
    public static void Main()
    {
        double apple = 0.1;
        double pear = 0.2;

        // Keep these checks intact.
        Check.True(apple + pear == 0.3m);
    }
}
