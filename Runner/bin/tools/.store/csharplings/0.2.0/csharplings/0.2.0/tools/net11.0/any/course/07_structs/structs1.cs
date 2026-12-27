namespace csharplings._07_structs;

public class structs1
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
        if (!(green == new Color(0, 255, 0) && tuple == (0, 255, 0)))
            throw new Exception("Check failed: green == new Color(0, 255, 0) && tuple == (0, 255, 0)");
    }
}
