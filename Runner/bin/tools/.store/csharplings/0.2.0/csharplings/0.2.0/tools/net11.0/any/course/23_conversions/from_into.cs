namespace csharplings._23_conversions;

public class from_into
{
    // TODO: Convert name,age to Person. Fall back to John,30 for invalid input.
    record Person(string Name, byte Age)
    {
        public static implicit operator Person(string text)
        {
            
            return new Person("John", 30);
        }
    }

    public static void Main()
    {
        Person mark = "Mark,20", invalid = "bad";

        // Keep these checks intact.
        if (!(mark == new Person("Mark", 20) && invalid == new Person("John", 30) && (Person)",3" == invalid && (Person)"A,3,4" == invalid))
            throw new Exception("Check failed: mark == new Person(\"Mark\", 20) && invalid == new Person(\"John\", 30) && (Person)\",3\" == invalid && (Person)\"A,3,4\" == invalid");
    }
}
