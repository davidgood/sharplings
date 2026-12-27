namespace csharplings._03_if;

public class if3
{
    // TODO: Match each animal with its habitat.
    static string Habitat(string animal) => animal switch
    {
        "gopher" => "Burrow",
        "snake" => "Beach",
        "crab" => "Desert",
        _ => "?"
    };

    public static void Main()
    {


        // Keep these checks intact.
        if (!(Habitat("gopher") == "Burrow" && Habitat("snake") == "Desert"))
            throw new Exception("Check failed: Habitat(\"gopher\") == \"Burrow\" && Habitat(\"snake\") == \"Desert\"");
        if (!(Habitat("crab") == "Beach" && Habitat("dinosaur") == "Unknown"))
            throw new Exception("Check failed: Habitat(\"crab\") == \"Beach\" && Habitat(\"dinosaur\") == \"Unknown\"");
    }
}
