namespace sharplings._04_primitive_types;

public class primitive_types5
{
    public static void Main()
    {
        var cat = ("Furry McFurson", 3.5);
        var (name, age) = cat;

        Console.WriteLine($"{name} is {age} years old.");
    }
}
