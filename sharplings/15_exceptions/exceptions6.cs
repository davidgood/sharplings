namespace sharplings._15_exceptions;

public class exceptions6
{
    // TODO: Turn OutOfStockException into a real exception that carries a message.
    class OutOfStockException { }

    static void Buy(int stock)
    {
        if (stock == 0) throw new OutOfStockException("Sold out");
    }

    public static void Main()
    {
        string message = "";
        try { Buy(0); }
        catch (OutOfStockException e) { message = e.Message; }

        // Keep these checks intact.
        Check.Equal("Sold out", message);
    }
}
