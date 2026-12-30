namespace sharplings._quizzes;

public class quiz1
{
    // TODO: Apples cost 2 each through 40. Above 40, every apple costs 1.
    static int Price(int apples) => 0;

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(70, Price(35));
        Check.Equal(80, Price(40));
        Check.Equal(41, Price(41));
        Check.Equal(65, Price(65));
    }
}
