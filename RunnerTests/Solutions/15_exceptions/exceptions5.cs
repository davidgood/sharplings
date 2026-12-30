namespace sharplings._15_exceptions;

public class exceptions5
{
    class Door : IDisposable
    {
        public bool IsOpen { get; private set; } = true;
        public void Dispose() => IsOpen = false;
    }

    static void Walk() => throw new InvalidOperationException("Tripped!");

    static void Enter(Door door)
    {
        using (door)
        {
            Walk();
        }
    }

    public static void Main()
    {
        var door = new Door();

        // Keep these checks intact.
        Check.Throws<InvalidOperationException>(() => Enter(door));
        Check.True(!door.IsOpen);
    }
}
