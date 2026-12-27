namespace csharplings._23_conversions;

public class from_str
{
    // TODO: Parse name,age and distinguish length, missing name, and bad age errors.
    record Person(string Name, byte Age);
    enum Error { Length, Name, Age }
    static (Person? Value, Error? Failure) Parse(string text)
    {
        return (null, Error.Length);
    }

    public static void Main()
    {


        // Keep these checks intact.
        if (!(Parse("").Failure == Error.Length && Parse(",3").Failure == Error.Name))
            throw new Exception("Check failed: Parse(\"\").Failure == Error.Length && Parse(\",3\").Failure == Error.Name");
        if (!(Parse("A,256").Failure == Error.Age && Parse("John,30").Value == new Person("John", 30)))
            throw new Exception("Check failed: Parse(\"A,256\").Failure == Error.Age && Parse(\"John,30\").Value == new Person(\"John\", 30)");
    }
}
