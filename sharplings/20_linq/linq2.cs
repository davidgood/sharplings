namespace sharplings._20_linq;

public class linq2
{
    // TODO: List the names of the products that are in stock and within the budget.
    record Product(string Name, decimal Price, bool InStock);

    static List<string> Affordable(Product[] products, decimal budget) =>
        products
            .Select(p => p.Name)
            .ToList();

    public static void Main()
    {
        Product[] products =
        [
            new("Pen", 2m, true), new("Bag", 40m, true),
            new("Mug", 8m, false), new("Book", 10m, true)
        ];

        // Keep these checks intact.
        Check.Sequence(["Pen", "Book"], Affordable(products, 10m));
    }
}
