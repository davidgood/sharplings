namespace csharplings._07_structs;

public class structs3
{
    // TODO: Fix both return types.
    record struct Package(string From, string To, int Grams)
    {
        public void IsInternational() => From != To;
        public void Fees(int centsPerGram) => Grams * centsPerGram;
    }

    public static void Main()
    {
        var p = new Package("US", "CA", 1500);

        // Keep these checks intact.
        if (!(p.IsInternational() && !new Package("US", "US", 1).IsInternational()))
            throw new Exception("Check failed: p.IsInternational() && !new Package(\"US\", \"US\", 1).IsInternational()");
        if (!(p.Fees(3) == 4500 && p.Fees(6) == 9000))
            throw new Exception("Check failed: p.Fees(3) == 4500 && p.Fees(6) == 9000");
    }
}
