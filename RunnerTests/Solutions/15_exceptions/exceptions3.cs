namespace sharplings._15_exceptions;

public class exceptions3
{
    static int NextAge(int age)
    {
        if (age < 0) throw new ArgumentOutOfRangeException(nameof(age));
        return age + 1;
    }

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(31, NextAge(30));
        Check.Equal(1, NextAge(0));
        Check.Throws<ArgumentOutOfRangeException>(() => NextAge(-1));
    }
}
