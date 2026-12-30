namespace sharplings._10_enums;

public class enums3
{
    // TODO: Process all five messages with a switch.
    abstract record Message;
    record Resize(int Width, int Height) : Message;
    record Move(int X, int Y) : Message;
    record Echo(string Text) : Message;
    record ChangeColor(byte R, byte G, byte B) : Message;
    record Quit : Message;

    public static void Main()
    {
        Message[] messages = [new Resize(10, 30), new Move(10, 15),
            new Echo("Hello world!"), new ChangeColor(200, 255, 255), new Quit()];
        int width = 0, height = 0, x = 0, y = 0;
        string text = "";
        (int, int, int) color = default;
        bool quit = false;
        foreach (var message in messages)
        {
            switch (message)
            {
                case Resize size: (width, height) = (size.Width, size.Height); break;
                // Handle the remaining messages.
            }
        }

        // Keep these checks intact.
        Check.Equal((10, 30), (width, height));
        Check.Equal((10, 15), (x, y));
        Check.Equal("Hello world!", text);
        Check.Equal((200, 255, 255), color);
        Check.True(quit);
    }
}
