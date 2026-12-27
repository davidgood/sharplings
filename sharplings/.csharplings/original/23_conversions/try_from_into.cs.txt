namespace csharplings._23_conversions;

public class try_from_into
{
    // TODO: Convert an RGB tuple, array or slice. Reject wrong lengths and channels outside 0–255.
    record Color(byte R, byte G, byte B);
    static Color? Convert((int R, int G, int B) rgb) => null;
    static Color? Convert(ReadOnlySpan<int> rgb)
    {
        return null;
    }

    public static void Main()
    {
        int[] values = [0, 1, 2, 3];

        // Keep these checks intact.
        if (!(Convert((0, 255, 2)) == new Color(0, 255, 2) && Convert((256, 0, 0)) == null))
            throw new Exception("Check failed: Convert((0, 255, 2)) == new Color(0, 255, 2) && Convert((256, 0, 0)) == null");
        if (!(Convert([0, 1]) == null && Convert([-1, 1, 2]) == null && Convert(values.AsSpan(1)) == new Color(1, 2, 3)))
            throw new Exception("Check failed: Convert([0, 1]) == null && Convert([-1, 1, 2]) == null && Convert(values.AsSpan(1)) == new Color(1, 2, 3)");
    }
}
