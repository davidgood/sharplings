namespace sharplings._12_namespaces;

using Fruit = namespaces2.Pear;
using Vegetable = namespaces2.Cucumber;
public class namespaces2
{
    public class Pear { public const string Name = "Pear"; }
    public class Cucumber { public const string Name = "Cucumber"; }

    public static void Main()
    {
        Console.WriteLine($"{Fruit.Name} and {Vegetable.Name}");
    }
}
