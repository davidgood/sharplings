namespace sharplings._03_if;

public class if3
{
    static string Habitat(string animal) => animal switch
    {
        "gopher" => "Burrow",
        "snake" => "Desert",
        "crab" => "Beach",
        _ => "Unknown"
    };

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal("Burrow", Habitat("gopher"));
        Check.Equal("Desert", Habitat("snake"));
        Check.Equal("Beach", Habitat("crab"));
        Check.Equal("Unknown", Habitat("dinosaur"));
    }
}
