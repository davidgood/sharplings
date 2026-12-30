namespace sharplings._08_classes;

public class classes3
{
    class Rectangle
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public int Area => Width * Height;
    }

    public static void Main()
    {
        var r = new Rectangle { Width = 3, Height = 4 };

        // Keep these checks intact.
        Check.Equal(12, r.Area);
        r.Width = 10;
        Check.Equal(40, r.Area);
    }
}
