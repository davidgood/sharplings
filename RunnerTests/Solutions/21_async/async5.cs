namespace sharplings._21_async;

public class async5
{
    static void Send(System.Collections.Concurrent.ConcurrentQueue<int> queue, int start)
    {
        foreach (int n in Enumerable.Range(start, 5)) queue.Enqueue(n);
    }

    public static void Main()
    {
        var queue = new System.Collections.Concurrent.ConcurrentQueue<int>();
        var first = Task.Run(() => Send(queue, 1));
        var second = Task.Run(() => Send(queue, 6));
        Task.WaitAll(first, second);

        // Keep these checks intact.
        Check.Sequence(Enumerable.Range(1, 10), queue.Order());
    }
}
