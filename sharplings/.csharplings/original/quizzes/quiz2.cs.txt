namespace csharplings._quizzes;

public class quiz2
{
    // TODO: Transform each string in order. Append repeats "bar" Count times.
    enum Command { Uppercase, Trim, Append }

    static List<string> Transform(List<(string Text, Command Action, int Count)> input)
    {
        List<string> results = [];
        foreach (var (text, action, count) in input)
        {
            // Implement all three commands.
        }
        return results;
    }

    public static void Main()
    {
        var output = Transform([("hello", Command.Uppercase, 0), (" rome ", Command.Trim, 0),
            ("foo", Command.Append, 1), ("bar", Command.Append, 5)]);

        // Keep these checks intact.
        if (!(output.SequenceEqual(["HELLO", "rome", "foobar", "barbarbarbarbarbar"])))
            throw new Exception("Check failed: output.SequenceEqual([\"HELLO\", \"rome\", \"foobar\", \"barbarbarbarbarbar\"])");
    }
}
