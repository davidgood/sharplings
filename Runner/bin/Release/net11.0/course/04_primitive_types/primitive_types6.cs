namespace csharplings._04_primitive_types;

public class primitive_types6
{
    // TODO: Access the second tuple item.
    public static void Main()
    {
        var numbers = (1, 2, 3);
        int second = numbers.Item1;

        // Keep these checks intact.
        if (!(second == 2))
            throw new Exception("Check failed: second == 2");
    }
}
