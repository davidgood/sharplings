namespace sharplings._04_primitive_types;

public class primitive_types2
{
    public static void Main()
    {
        char yourCharacter = '7';
        char example = 'A';
        Console.WriteLine(char.IsLetter(example));

        Console.WriteLine(char.IsDigit(yourCharacter));
    }
}
