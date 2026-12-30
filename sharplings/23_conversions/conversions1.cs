namespace sharplings._23_conversions;

public class conversions1
{
    // TODO: Convert each number to an int by cutting off or rounding the fraction.
    static int CutOff(double number) => number;
    static int Round(double number) => number;

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(3, CutOff(3.9));
        Check.Equal(4, Round(3.9));
        Check.Equal(3, Round(3.2));
    }
}
