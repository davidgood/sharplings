namespace sharplings._08_classes;

public class classes1
{
    // TODO: Create a Dog object and name it Rex.
    class Dog
    {
        public string Name = "Nobody";
        public string Speak() => $"{Name} says woof!";
    }

    public static void Main()
    {
        Dog dog;

        // Keep these checks intact.
        Check.Equal("Rex says woof!", dog.Speak());
    }
}
