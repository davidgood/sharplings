namespace csharplings._11_hashmaps;

public class hashmaps2
{
    // TODO: Insert missing fruits without changing existing quantities.
    enum Fruit { Apple, Mango, Lychee, Banana, Pineapple }

    public static void Main()
    {
        var basket = new Dictionary<Fruit, int>
        {
            [Fruit.Apple] = 4, [Fruit.Mango] = 2, [Fruit.Lychee] = 5
        };
        foreach (Fruit fruit in Enum.GetValues<Fruit>())
            basket[fruit] = 1;

        // Keep these checks intact.
        if (!(basket.Count == 5 && basket.Values.All(n => n > 0)))
            throw new Exception("Check failed: basket.Count == 5 && basket.Values.All(n => n > 0)");
        if (!(basket[Fruit.Apple] == 4 && basket[Fruit.Mango] == 2 && basket[Fruit.Lychee] == 5))
            throw new Exception("Check failed: basket[Fruit.Apple] == 4 && basket[Fruit.Mango] == 2 && basket[Fruit.Lychee] == 5");
    }
}
