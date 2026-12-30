namespace sharplings._02_functions;

public class functions5
{
    static int Square(int num)
    {
        int result = num * num;
        return result;
    }

    public static void Main()
    {
        Console.WriteLine($"The square of 3 is {Square(3)}");
    }
}
