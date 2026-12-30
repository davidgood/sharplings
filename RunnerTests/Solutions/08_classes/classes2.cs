namespace sharplings._08_classes;

public class classes2
{
    class Book
    {
        public string Title;
        public int Pages;

        public Book(string title, int pages)
        {
            Title = title;
            Pages = pages;
        }
    }

    public static void Main()
    {
        var book = new Book("C# Basics", 250);

        // Keep these checks intact.
        Check.Equal("C# Basics", book.Title);
        Check.Equal(250, book.Pages);
    }
}
