namespace sharplings._10_enums;

public class enums2
{
    abstract record Message;
    record Resize(int W, int H) : Message;
    record Move(int X, int Y) : Message;
    record Echo(string T) : Message;
    record ChangeColor(byte R, byte G, byte B) : Message;
    record Quit : Message;

    public static void Main()
    {
        Message[] messages = [new Resize(10, 30), new Move(10, 15),
            new Echo("Hello world!"), new ChangeColor(200, 255, 255), new Quit()];
        foreach (var m in messages) Console.WriteLine(m);
    }
}
