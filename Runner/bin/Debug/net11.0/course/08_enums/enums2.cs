namespace csharplings._08_enums;

public class enums2
{
    // TODO: Give each record the payload used by its constructor.
    abstract record Message;
    record Resize : Message;
    record Move : Message;
    record Echo : Message;
    record ChangeColor : Message;
    record Quit : Message;

    public static void Main()
    {
        Message[] messages = [new Resize(10, 30), new Move(10, 15),
            new Echo("Hello world!"), new ChangeColor(200, 255, 255), new Quit()];
        foreach (var m in messages) Console.WriteLine(m);
    }
}
