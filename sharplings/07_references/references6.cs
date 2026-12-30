namespace sharplings._07_references;

public class references6
{
    // TODO: Give all three players the same scoreboard.
    public static void Main()
    {
        var scoreboard = new List<int>();
        var players = new List<int>[3];
        for (int i = 0; i < players.Length; i++)
            players[i] = new List<int>();

        players[0].Add(10);

        // Keep these checks intact.
        Check.Sequence([10], scoreboard);
        Check.Sequence([10], players[2]);
    }
}
