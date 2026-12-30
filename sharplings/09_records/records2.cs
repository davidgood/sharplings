namespace sharplings._09_records;

public class records2
{
    // TODO: Construct green as a record struct and a tuple. Instantiate the marker.
    record struct Color(byte Red, byte Green, byte Blue);
    struct Marker { }

    public static void Main()
    {
        Color green = default;
        (byte, byte, byte) tuple = default;
        Marker marker = null;
        _ = marker;

        // Keep these checks intact.
        Check.Equal(new Color(0, 255, 0), green);
        Check.Equal((0, 255, 0), tuple);
    }
}
