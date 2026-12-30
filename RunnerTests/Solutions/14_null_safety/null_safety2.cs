namespace sharplings._14_null_safety;

public class null_safety2
{
    record struct Point(int X, int Y);

    public static void Main()
    {
        Point? location = new Point(4, 8);
        if (location is Point p) Console.WriteLine(p.X);
        Console.WriteLine(location);
    }
}
