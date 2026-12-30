namespace sharplings._15_exceptions;

public class exceptions3
{
    // TODO: Throw an ArgumentOutOfRangeException if the age is negative.
    static int NextAge(int age)
    {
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
