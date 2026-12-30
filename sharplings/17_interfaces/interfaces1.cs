namespace sharplings._17_interfaces;

public class interfaces1
{
    // TODO: Keep the promise that Square makes to the IShape interface.
    interface IShape
    {
        int Area();
    }

    class Square : IShape
    {
        public int Side { get; set; }

    }

    public static void Main()
    {
        IShape shape = new Square { Side = 3 };

        // Keep these checks intact.
        Check.Equal(9, shape.Area());
    }
}
