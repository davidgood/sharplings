namespace sharplings._09_records;

public class records3
{
    // TODO: Copy the template using with. Change only the name and count.
    record struct Order(string Name, int Year, bool ByEmail, int Item, int Count);

    public static void Main()
    {
        var template = new Order("Bob", 2019, true, 123, 0);
        var order = template;

        // Keep these checks intact.
        Check.Equal(new Order("Hacker in C#", 2019, true, 123, 1), order);
        Check.Equal(0, template.Count);
    }
}
