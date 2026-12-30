namespace sharplings._13_dictionaries;

public class dictionaries2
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
        Check.Equal(5, basket.Count);
        Check.True(basket.Values.All(n => n > 0));
        Check.Equal(4, basket[Fruit.Apple]);
        Check.Equal(2, basket[Fruit.Mango]);
        Check.Equal(5, basket[Fruit.Lychee]);
    }
}
