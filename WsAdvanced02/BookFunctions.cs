namespace WsAdvanced02;

public class BookFunctions
{
    public static string GetTitle(Book book)
    {

        if(book is not null)
        {
            return $"Title : {book.Title}";
        }
        return "not found";
    }


    public static string GetAuthors(Book book)
    {
        if (book is not null)
        {
            string authors=string.Join(',',book.Authors);
            return $"Authors : {authors}";
        }
        return "not found";
    }


    public static string GetPrice(Book book)
    {
        if (book is not null)
        {
            return $"Price : {book.Price}";
        }
        return "not found";
    }
}