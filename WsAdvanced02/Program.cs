namespace WsAdvanced02
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Book> books = new List<Book>()
            {
                new Book("1","C#",new []{"nada","omar","rana"},DateTime.Now,20),
                new Book("2","Java",new []{"nada","omar","rana"},DateTime.Now,30),
                new Book("3","Linq",new []{"nada","omar","rana"},DateTime.Now,50),
            };



            //BookDelegate title = BookFunctions.GetTitle;
            //BookDelegate authors = BookFunctions.GetAuthors;
            //BookDelegate price = BookFunctions.GetPrice;


            //LibraryEngine.ProcessBooks(books, title);
            //LibraryEngine.ProcessBooks(books, price);


            Func<Book, string> func = BookFunctions.GetTitle;
            //LibraryEngine.ProcessBooks2(books, func);


            //LibraryEngine.ProcessBooks2(books, delegate(Book b) { return b.ISBN; });

            LibraryEngine.ProcessBooks2(books, b=> $"publication date : {b.PublicationDate}");


        }
    }
}