namespace csharplings._11_hashmaps;

public class hashmaps1
{
    // TODO: Declare a fruit dictionary. Include three or more kinds and five or more pieces.
    public static void Main()
    {
        var basket = new();
        basket["Apple"] = 2;
        

        // Keep these checks intact.
        if (!(basket.Count >= 3 && basket.Values.Sum() >= 5))
            throw new Exception("Check failed: basket.Count >= 3 && basket.Values.Sum() >= 5");
    }
}
