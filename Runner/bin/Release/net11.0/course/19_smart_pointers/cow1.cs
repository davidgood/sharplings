namespace csharplings._19_smart_pointers;

public class cow1
{
    // TODO: Copy only if a negative number needs changing. Never modify the input.
    static int[] Absolute(int[] numbers)
    {
        
        return numbers.Select(Math.Abs).ToArray();
    }

    public static void Main()
    {
        int[] positive = [1, 2], mixed = [-1, 2];

        // Keep these checks intact.
        if (!(ReferenceEquals(positive, Absolute(positive))))
            throw new Exception("Check failed: ReferenceEquals(positive, Absolute(positive))");
        if (!(Absolute(mixed).SequenceEqual([1, 2]) && mixed[0] == -1))
            throw new Exception("Check failed: Absolute(mixed).SequenceEqual([1, 2]) && mixed[0] == -1");
    }
}
