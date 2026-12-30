namespace sharplings._13_dictionaries;

public class dictionaries1
{
    // TODO: Declare a fruit dictionary. Include three or more kinds and five or more pieces.
    public static void Main()
    {
        var basket = new();
        basket["Apple"] = 2;
        

        // Keep these checks intact.
        Check.True(basket.Count >= 3);
        Check.True(basket.Values.Sum() >= 5);
    }
}
