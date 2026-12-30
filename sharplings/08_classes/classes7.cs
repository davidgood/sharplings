namespace sharplings._08_classes;

public class classes7
{
    // TODO: Describe a person as name (age) by overriding ToString.
    class Person
    {
        public string Name { get; }
        public int Age { get; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

    }

    public static void Main()
    {
        var ada = new Person("Ada", 36);

        // Keep these checks intact.
        Check.Equal("Ada (36)", ada.ToString());
        Check.Equal("Hello, Ada (36)", $"Hello, {ada}");
    }
}
