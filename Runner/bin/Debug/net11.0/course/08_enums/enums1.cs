namespace csharplings._08_enums;

public class enums1
{
    // TODO: Declare the missing message kinds.
    enum Message { Resize }

    public static void Main()
    {
        foreach (var kind in new[] { Message.Resize, Message.Move, Message.Echo, Message.ChangeColor, Message.Quit })
            Console.WriteLine(kind);
    }
}
