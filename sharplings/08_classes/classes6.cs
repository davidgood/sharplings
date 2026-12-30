namespace sharplings._08_classes;

public class classes6
{
    // TODO: Let Cat and Duck replace the sound they inherit.
    class Animal
    {
        public virtual string Sound() => "...";
    }

    class Cat : Animal
    {
        public string Sound() => "Meow";
    }

    class Duck : Animal
    {
        public string Sound() => "Quack";
    }

    public static void Main()
    {
        Animal[] animals = [new Cat(), new Duck(), new Animal()];

        // Keep these checks intact.
        Check.Equal("Meow", animals[0].Sound());
        Check.Equal("Quack", animals[1].Sound());
        Check.Equal("...", animals[2].Sound());
    }
}
