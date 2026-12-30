namespace sharplings._09_records;

public class records4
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
        Check.True(p.IsInternational());
        Check.True(!new Package("US", "US", 1).IsInternational());
        Check.Equal(4500, p.Fees(3));
        Check.Equal(9000, p.Fees(6));
    }
}
