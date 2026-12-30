namespace sharplings._17_interfaces;

public class interfaces1
{
    interface IShape
    {
        int Area();
    }

    class Square : IShape
    {
        public int Side { get; set; }

        public int Area() => Side * Side;
    }

    public static void Main()
    {
        IShape shape = new Square { Side = 3 };

        // Keep these checks intact.
        Check.Equal(9, shape.Area());
    }
}
