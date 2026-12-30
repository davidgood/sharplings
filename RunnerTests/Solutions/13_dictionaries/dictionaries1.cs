namespace sharplings._13_dictionaries;

public class dictionaries1
{
    public static void Main()
    {
        var basket = new Dictionary<string, int>();
        basket["Pear"] = 2;
        basket["Fig"] = 1;
        basket["Apple"] = 2;

        // Keep these checks intact.
        Check.True(basket.Count >= 3);
        Check.True(basket.Values.Sum() >= 5);
    }
}
