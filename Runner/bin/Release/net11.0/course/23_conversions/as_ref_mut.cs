namespace csharplings._23_conversions;

public class as_ref_mut
{
    // TODO: Count UTF-8 bytes and Unicode scalars. Add a numeric constraint to square by reference.
    static int Bytes(ReadOnlySpan<char> s) => s.Length;
    static int Characters(string s) => s.Length;
    static void Square<T>(ref T value) => value *= value;

    public static void Main()
    {
        int number = 3;
        Square(ref number);

        // Keep these checks intact.
        if (!(Bytes("Café") == 5 && Characters("Café") == 4 && Characters("🌱") == 1 && number == 9))
            throw new Exception("Check failed: Bytes(\"Café\") == 5 && Characters(\"Café\") == 4 && Characters(\"🌱\") == 1 && number == 9");
    }
}
