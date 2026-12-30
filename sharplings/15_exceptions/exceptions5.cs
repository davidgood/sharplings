namespace sharplings._15_exceptions;

public class exceptions5
{
    // TODO: Close the door even if Walk throws an exception.
    class Door : IDisposable
    {
        public bool IsOpen { get; private set; } = true;
        public void Dispose() => IsOpen = false;
    }

    static void Walk() => throw new InvalidOperationException("Tripped!");

    static void Enter(Door door)
    {
        Walk();
        door.Dispose();
    }

    public static void Main()
    {
        var door = new Door();

        // Keep these checks intact.
        Check.Throws<InvalidOperationException>(() => Enter(door));
        Check.True(!door.IsOpen);
    }
}
