namespace csharplings._07_structs;

public class structs2
{
    // TODO: Copy the template using with. Change only the name and count.
    record struct Order(string Name, int Year, bool ByEmail, int Item, int Count);

    public static void Main()
    {
        var template = new Order("Bob", 2019, true, 123, 0);
        var order = template;

        // Keep these checks intact.
        if (!(order == new Order("Hacker in C#", 2019, true, 123, 1) && template.Count == 0))
            throw new Exception("Check failed: order == new Order(\"Hacker in C#\", 2019, true, 123, 1) && template.Count == 0");
    }
}
