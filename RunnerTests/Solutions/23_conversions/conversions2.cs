namespace sharplings._23_conversions;

public class conversions2
{
    record Person(string Name, int Age)
    {
        public static bool TryParse(string text, out Person? person)
        {
            person = null;
            string[] parts = text.Split(',');
            if (parts.Length != 2) return false;
            if (parts[0] == "") return false;
            if (!int.TryParse(parts[1], out int age)) return false;

            person = new Person(parts[0], age);
            return true;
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
