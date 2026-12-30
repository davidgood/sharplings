namespace sharplings._08_classes;

public class classes5
{
    // TODO: Make all tickets share one counter by adding one keyword.
    class Ticket
    {
        private int sold = 0;
        public int Number { get; }

        public Ticket()
        {
            sold++;
            Number = sold;
        }
    }

    public static void Main()
    {
        var first = new Ticket();
        var second = new Ticket();
        var third = new Ticket();

        // Keep these checks intact.
        Check.Equal(1, first.Number);
        Check.Equal(2, second.Number);
        Check.Equal(3, third.Number);
    }
}
