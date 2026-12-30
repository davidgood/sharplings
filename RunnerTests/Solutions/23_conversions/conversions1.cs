namespace sharplings._23_conversions;

public class conversions1
{
    static int CutOff(double number) => (int)number;
    static int Round(double number) => (int)Math.Round(number);

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(3, CutOff(3.9));
        Check.Equal(4, Round(3.9));
        Check.Equal(3, Round(3.2));
    }
}
