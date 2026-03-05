namespace WsAdvanced02;
public delegate string BookDelegate(Book book);
public class LibraryEngine
{
    public static void ProcessBooks(List<Book> books, BookDelegate fPtr)
    {
        foreach (var book in books)
        {
            Console.WriteLine(fPtr(book));
        }
    }


    public static void ProcessBooks2(List<Book> books, Func<Book,string> fPtr)
    {
        foreach (var book in books)
        {
            Console.WriteLine(fPtr(book));
        }
    }




}