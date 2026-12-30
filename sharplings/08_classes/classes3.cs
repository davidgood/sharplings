namespace sharplings._08_classes;

public class classes3
{
    // TODO: Add an Area property that is calculated from Width and Height.
    class Rectangle
    {
        public int Width { get; set; }
        public int Height { get; set; }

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
