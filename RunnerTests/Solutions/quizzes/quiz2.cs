namespace sharplings._quizzes;

public class quiz2
{
    enum Command { Uppercase, Trim, Append }

    static List<string> Transform(List<(string Text, Command Action, int Count)> input)
    {
        List<string> results = [];
        foreach (var (text, action, count) in input)
        {
            switch (action)
            {
                case Command.Uppercase:
                    results.Add(text.ToUpperInvariant());
                    break;
                case Command.Trim:
                    results.Add(text.Trim());
                    break;
                case Command.Append:
                    results.Add(text + string.Concat(Enumerable.Repeat("bar", count)));
                    break;
            }
        }
        return results;
    }

    public static void Main()
    {
        var output = Transform([("hello", Command.Uppercase, 0), (" rome ", Command.Trim, 0),
            ("foo", Command.Append, 1), ("bar", Command.Append, 5)]);

        // Keep these checks intact.
        Check.Sequence(["HELLO", "rome", "foobar", "barbarbarbarbarbar"], output);
    }
}
