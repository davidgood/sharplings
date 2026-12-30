namespace sharplings._19_delegates;

public class delegates3
{
    // TODO: Apply the change function to every number.
    static int[] Apply(int[] numbers, Func<int, int> change)
    {
        var result = new int[numbers.Length];
        for (int i = 0; i < numbers.Length; i++)
            result[i] = numbers[i];
        return result;
    }

    static int Square(int n) => n * n;

    public static void Main()
    {
        // Keep these checks intact.
        Check.Sequence([11, 12, 13], Apply([1, 2, 3], n => n + 10));
        Check.Sequence([1, 4, 9], Apply([1, 2, 3], Square));
    }
}
