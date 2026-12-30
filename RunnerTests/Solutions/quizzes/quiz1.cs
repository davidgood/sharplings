namespace sharplings._quizzes;

public class quiz1
{
    static int Price(int apples) => apples > 40 ? apples : apples * 2;

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal(70, Price(35));
        Check.Equal(80, Price(40));
        Check.Equal(41, Price(41));
        Check.Equal(65, Price(65));
    }
}
