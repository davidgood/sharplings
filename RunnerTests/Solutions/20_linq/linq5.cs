namespace sharplings._20_linq;

public class linq5
{
    enum Progress { Todo, Done }
    static int Count(Dictionary<string, Progress> map, Progress target) => map.Values.Count(v => v == target);
    static int Total(Dictionary<string, Progress>[] maps, Progress target) => maps.Sum(m => Count(m, target));

    public static void Main()
    {
        var map = new Dictionary<string, Progress> { ["a"] = Progress.Done, ["b"] = Progress.Done, ["c"] = Progress.Todo };

        // Keep these checks intact.
        Check.Equal(2, Count(map, Progress.Done));
        Check.Equal(2, Total([map, map], Progress.Todo));
    }
}
