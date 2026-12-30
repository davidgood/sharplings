namespace sharplings._13_dictionaries;

public class dictionaries3
{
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
            var oldA = scores.GetValueOrDefault(a);
            scores[a] = (oldA.Scored + x, oldA.Conceded + y);
            var oldB = scores.GetValueOrDefault(b);
            scores[b] = (oldB.Scored + y, oldB.Conceded + x);
        }

        // Keep these checks intact.
        Check.Equal(6, scores.Count);
        Check.Equal((6, 4), scores["England"]);
        Check.Equal((0, 3), scores["Spain"]);
    }
}
