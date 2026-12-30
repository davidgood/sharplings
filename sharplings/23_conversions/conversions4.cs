namespace sharplings._23_conversions;

public class conversions4
{
    // TODO: Convert Celsius to Fahrenheit: multiply by 9, divide by 5 and add 32.
    record struct Fahrenheit(double Degrees);

    record struct Celsius(double Degrees)
    {
        public static implicit operator Fahrenheit(Celsius c) => new Fahrenheit(c.Degrees);
    }

    public static void Main()
    {
        Fahrenheit freezing = new Celsius(0);
        Fahrenheit boiling = new Celsius(100);

        // Keep these checks intact.
        Check.Equal(32.0, freezing.Degrees);
        Check.Equal(212.0, boiling.Degrees);
    }
}
