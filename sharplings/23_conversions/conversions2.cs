namespace sharplings._23_conversions;

public class conversions2
{
    // TODO: Parse text such as "Ada,36" and return false if anything is wrong.
    record Person(string Name, int Age)
    {
        public static bool TryParse(string text, out Person? person)
        {
            person = null;
            return false;
        }
    }

    public static void Main()
    {
        // Keep these checks intact.
        Check.True(Person.TryParse("Ada,36", out var ada));
        Check.Equal(new Person("Ada", 36), ada);
        Check.True(!Person.TryParse("", out _));
        Check.True(!Person.TryParse(",36", out _));
        Check.True(!Person.TryParse("Ada,old", out _));
        Check.True(!Person.TryParse("Ada,36,London", out _));
    }
}
