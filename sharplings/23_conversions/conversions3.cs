namespace sharplings._23_conversions;

public class conversions3
{
    // TODO: Return null unless all three values are from 0 to 255.
    record Color(byte R, byte G, byte B);

    static Color? FromInts(int r, int g, int b)
    {
        return new Color((byte)r, (byte)g, (byte)b);
    }

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(new Color(0, 255, 2), FromInts(0, 255, 2));
        Check.Equal(null, FromInts(256, 0, 0));
        Check.Equal(null, FromInts(0, -1, 0));
        Check.Equal(null, FromInts(0, 0, 1000));
    }
}
