namespace sharplings._24_spans;

public class spans4
{
    // TODO: Allow Book to contain stack-only character spans.
    struct Book
    {
        public ReadOnlySpan<char> Author;
        public ReadOnlySpan<char> Title;
    }

    public static void Main()
    {
        Book book = new() { Author = "George Orwell", Title = "1984" };
        Console.WriteLine($"{book.Title} by {book.Author}");
    }
}
