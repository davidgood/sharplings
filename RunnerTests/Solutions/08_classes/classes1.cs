namespace sharplings._08_classes;

public class classes1
{
    class Dog
    {
        public string Name = "Nobody";
        public string Speak() => $"{Name} says woof!";
    }

    public static void Main()
    {
        Dog dog = new Dog();
        dog.Name = "Rex";

        // Keep these checks intact.
        Check.Equal("Rex says woof!", dog.Speak());
    }
}
