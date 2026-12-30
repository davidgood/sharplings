namespace sharplings._09_records;

public class records2
{
    record struct Color(byte Red, byte Green, byte Blue);
    struct Marker { }

    public static void Main()
    {
        Color green = new Color(0, 255, 0);
        (byte, byte, byte) tuple = (0, 255, 0);
        Marker marker = new Marker();
        _ = marker;

        // Keep these checks intact.
        Check.Equal(new Color(0, 255, 0), green);
        Check.Equal((0, 255, 0), tuple);
    }
}
