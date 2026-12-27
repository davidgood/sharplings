namespace csharplings._18_iterators;

public class iterators3
{
    // TODO: Divide exactly. Handle zero, overflow and a remainder before mapping the sequence.
    enum Error { Zero, Overflow, Remainder }
    static (long Value, Error? Failure) Divide(long a, long b)
    {
        
        return (a / b, null);
    }

    public static void Main()
    {
        long[] values = [27, 297, 38502, 81];
        var results = values.Select(n => Divide(n, 1)).ToArray();

        // Keep these checks intact.
        if (!(Divide(81, 0).Failure == Error.Zero && Divide(long.MinValue, -1).Failure == Error.Overflow))
            throw new Exception("Check failed: Divide(81, 0).Failure == Error.Zero && Divide(long.MinValue, -1).Failure == Error.Overflow");
        if (!(Divide(81, 6).Failure == Error.Remainder && results.All(r => r.Failure == null)))
            throw new Exception("Check failed: Divide(81, 6).Failure == Error.Remainder && results.All(r => r.Failure == null)");
        if (!(results.Select(r => r.Value).SequenceEqual(new long[] { 1, 11, 1426, 3 })))
            throw new Exception("Check failed: results.Select(r => r.Value).SequenceEqual(new long[] { 1, 11, 1426, 3 })");
    }
}
