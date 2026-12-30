namespace sharplings._14_null_safety;

public class null_safety4
{
    class Address { public string City { get; set; } = ""; }
    class Person { public Address? Address { get; set; } }

    static string CityOf(Person person) => person.Address?.City ?? "unknown";

    public static void Main()
    {
        var ada = new Person { Address = new Address { City = "London" } };
        var bob = new Person();

        // Keep these checks intact.
        Check.Equal("London", CityOf(ada));
        Check.Equal("unknown", CityOf(bob));
    }
}
