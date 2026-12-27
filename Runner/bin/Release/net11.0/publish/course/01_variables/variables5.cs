namespace csharplings._01_variables;

public class variables5
{
    static string number = "T-H-R-E-E"; // Don't change this line
    public static void Main() {
        Console.WriteLine("Spell a number: {0}", variables5.number);

        // TODO: Fix the compiler error by changing the line below without renaming the variable.
        number = 3;
        Console.WriteLine("Number plus two is: {0}", number + 2);
    }
}
