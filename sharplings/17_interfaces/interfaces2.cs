namespace sharplings._17_interfaces;

public class interfaces2
{
    // TODO: Implement the interface by storing each message in Messages.
    interface ILogger { void Log(string message); }

    class MemoryLogger : ILogger
    {
        public List<string> Messages { get; } = [];

    }

    static void Checkout(ILogger logger)
    {
        logger.Log("Started");
        logger.Log("Paid");
    }

    public static void Main()
    {
        var logger = new MemoryLogger();
        Checkout(logger);

        // Keep these checks intact.
        Check.Sequence(["Started", "Paid"], logger.Messages);
    }
}
