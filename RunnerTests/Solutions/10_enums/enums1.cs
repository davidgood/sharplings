namespace sharplings._10_enums;

public class enums1
{
    enum Message { Resize, Move, Echo, ChangeColor, Quit }

    public static void Main()
    {
        foreach (var kind in new[] { Message.Resize, Message.Move, Message.Echo, Message.ChangeColor, Message.Quit })
            Console.WriteLine(kind);
    }
}
