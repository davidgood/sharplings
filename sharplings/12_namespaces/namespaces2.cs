namespace sharplings._12_namespaces;

public class namespaces2
{
    // TODO: Add aliases for the two snack types above the class.
    public class Pear { public const string Name = "Pear"; }
    public class Cucumber { public const string Name = "Cucumber"; }

    public static void Main()
    {
        Console.WriteLine($"{Fruit.Name} and {Vegetable.Name}");
    }
}
