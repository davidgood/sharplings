namespace csharplings._18_iterators;

public class iterators5
{
    // TODO: Count matching states in one dictionary and across a collection using LINQ.
    enum Progress { Todo, Done }
    static int Count(Dictionary<string, Progress> map, Progress target) => 0;
    static int Total(Dictionary<string, Progress>[] maps, Progress target) => 0;

    public static void Main()
    {
        var map = new Dictionary<string, Progress> { ["a"] = Progress.Done, ["b"] = Progress.Done, ["c"] = Progress.Todo };

        // Keep these checks intact.
        if (!(Count(map, Progress.Done) == 2 && Total([map, map], Progress.Todo) == 2))
            throw new Exception("Check failed: Count(map, Progress.Done) == 2 && Total([map, map], Progress.Todo) == 2");
    }
}
