namespace csharplings._02_functions;

public class functions4
{
    // TODO: Fix the return type of SalePrice.
    static bool IsEven(int num) => num % 2 == 0;

    static void SalePrice(int price)
    {
        if (IsEven(price)) return price - 10;
        return price - 3;
    }

    public static void Main()
    {
        Console.WriteLine($"Your sale price is {SalePrice(51)}");
    }
}
