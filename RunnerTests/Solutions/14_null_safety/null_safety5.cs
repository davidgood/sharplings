namespace sharplings._14_null_safety;

public class null_safety5
{
    public static void Main()
    {
        string? word = "hello";
        if (word is string text) Console.WriteLine(text);
        var numbers = new Stack<int>([1, 2, 3]);
        int cursor = 3;
        while (numbers.TryPop(out int value))
        {
            if (value != cursor--) throw new Exception("Unexpected order");
        }

        // Keep these checks intact.
        Check.Equal(0, cursor);
    }
}
