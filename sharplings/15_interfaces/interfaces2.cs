namespace sharplings._15_traits;

public class Interfaces2
{
    // TODO: Implement the interface by appending Bar to the list.
    interface IAppendBar { void AppendBar(); }
    class Words : List<string>, IAppendBar
    {
        
    }

    public static void Main()
    {
        var words = new Words { "Foo" };
        words.AppendBar();

        // Keep these checks intact.
        if (!(words.SequenceEqual(["Foo", "Bar"])))
            throw new Exception("Check failed: words.SequenceEqual([\"Foo\", \"Bar\"])");
    }
}
