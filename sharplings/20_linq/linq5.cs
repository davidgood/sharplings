namespace sharplings._20_linq;

public class linq5
{
    // TODO: Count matching states in one dictionary and across a collection using LINQ.
    enum Progress { Todo, Done }
    static int Count(Dictionary<string, Progress> map, Progress target) => 0;
    static int Total(Dictionary<string, Progress>[] maps, Progress target) => 0;

    public static void Main()
    {
        var map = new Dictionary<string, Progress> { ["a"] = Progress.Done, ["b"] = Progress.Done, ["c"] = Progress.Todo };

        // Keep these checks intact.
        Check.Equal(2, Count(map, Progress.Done));
        Check.Equal(2, Total([map, map], Progress.Todo));
    }
}
