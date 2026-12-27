namespace csharplings._quizzes;

public class quiz1
{
    // TODO: Apples cost 2 each through 40. Above 40, every apple costs 1.
    static int Price(int apples) => 0;

    public static void Main()
    {


        // Keep these checks intact.
        if (!(Price(35) == 70 && Price(40) == 80 && Price(41) == 41 && Price(65) == 65))
            throw new Exception("Check failed: Price(35) == 70 && Price(40) == 80 && Price(41) == 41 && Price(65) == 65");
    }
}
