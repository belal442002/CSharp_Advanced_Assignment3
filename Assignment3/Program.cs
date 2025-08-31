namespace Assignment3
{
    public class Program
    {
        // User Defined Delegate Datatype
        public delegate string BookDelegate(Book B);
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>
        {
            new Book("123", "C# in Depth", ["Jon Skeet"], new DateTime(2019, 3, 23), 45.99m),
            new Book("456", "CLR via C#", ["Jeffrey Richter"], new DateTime(2012, 2, 14), 55.50m)
        };

            // a. User Defined Delegate
            Console.WriteLine("Titles (User Defined Delegate)");
            LibraryEngine.ProcessBooks(books, BookFunctions.GetTitle);

            // b. BCL Delegates (Func<Book,string>)
            Console.WriteLine("\nAuthors (BCL Delegate Func)");
            LibraryEngine.ProcessBooks(books, new BookDelegate(BookFunctions.GetAuthors));

            // c. Anonymous Method (GetISBN)
            Console.WriteLine("\nISBN (Anonymous Method)");
            LibraryEngine.ProcessBooks(books, delegate (Book b) { return b.ISBN; });

            // d. Lambda Expression (GetPublicationDate)
            Console.WriteLine("\nPublication Date (Lambda)");
            LibraryEngine.ProcessBooks(books, (Book b) => b.PublicationDate.ToShortDateString());
        }
    }
}
