namespace csharplings._12_options;

public class options1
{
    // TODO: Return 5 before 22:00, 0 at 22 or 23, and null outside 0–23.
    static int? Scoops(int hour) => null;

    public static void Main()
    {


        // Keep these checks intact.
        if (!(Scoops(0) == 5 && Scoops(21) == 5 && Scoops(22) == 0 && Scoops(23) == 0 && Scoops(24) == null))
            throw new Exception("Check failed: Scoops(0) == 5 && Scoops(21) == 5 && Scoops(22) == 0 && Scoops(23) == 0 && Scoops(24) == null");
    }
}
