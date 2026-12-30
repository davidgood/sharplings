namespace sharplings._09_records;

public class records1
{
    // TODO: Change one keyword so that points with the same coordinates are equal.
    class Point(int X, int Y);

    public static void Main()
    {
        var a = new Point(3, 4);
        var b = new Point(3, 4);

        // Keep these checks intact.
        Check.True(a == b);
        Check.Equal("Point { X = 3, Y = 4 }", a.ToString());
    }
}
