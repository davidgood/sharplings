namespace csharplings._11_hashmaps;

public class hashmaps3
{
    // TODO: Accumulate goals scored and conceded for both teams in every match.
    public static void Main()
    {
        string[] matches = ["England,France,4,2", "France,Italy,3,1", "Poland,Spain,2,0",
            "Germany,England,2,1", "England,Spain,1,0"];
        var scores = new Dictionary<string, (int Scored, int Conceded)>();
        foreach (string match in matches)
        {
            var fields = match.Split(',');
            string a = fields[0], b = fields[1];
            int x = int.Parse(fields[2]), y = int.Parse(fields[3]);
            // Update scores here.
        }

        // Keep these checks intact.
        if (!(scores.Count == 6 && scores["England"] == (6, 4) && scores["Spain"] == (0, 3)))
            throw new Exception("Check failed: scores.Count == 6 && scores[\"England\"] == (6, 4) && scores[\"Spain\"] == (0, 3)");
    }
}
