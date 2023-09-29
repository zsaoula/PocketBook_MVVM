// See https://aka.ms/new-console-template for more information
using Model;
using static System.Console;

WriteLine("Test LibraryStub.GetBookByISBN");
StubLib.LibraryStub libStub = new StubLib.LibraryStub();
var book = await libStub.GetBookByISBN("9782330033118");
WriteLine(book.Title);
WriteLine(new string('*', WindowWidth));
WriteLine();

WriteLine("Test Manager.GetBookByISBN");
Manager manager = new Manager(libStub, new StubLib.UserLibraryStub(libStub));
var book2 = await manager.GetBookByISBN("9782330033118");
WriteLine(book2.Title);
WriteLine(new string('*', WindowWidth));
WriteLine();

WriteLine("Test Manager.GetBooksByAuthor");
var booksFromHerbert = await manager.GetBooksByAuthor("herbert", 0, 10);
foreach(var b in booksFromHerbert.books)
{
    WriteLine($"\t{b.Title}");
}
WriteLine(new string('*', WindowWidth));
WriteLine();

WriteLine("Test Manager.GetBooks");
var books = await manager.GetBooksByTitle("", 0, 100);
foreach(var b in books.books)
{
    WriteLine($"\t{b.Title}");
}
WriteLine(new string('*', WindowWidth));
WriteLine();

WriteLine("Test Manager.AddBook");
var book1 = await manager.AddBookToCollection("OL25910297M");
book1.Status = Status.Finished;
book1.UserRating = 5;
book1.UserNote = "Trop bien !";
manager.UpdateBook(book1);

manager.AddBookToCollection("OL26210208M");
manager.AddBookToCollection("OL27258011M");
var mybooks = await manager.GetBooksFromCollection(0, 100);
foreach(var b in mybooks.books)
{
    WriteLine($"\t{b.Title} {b.UserRating ?? -1}");
}
WriteLine(new string('*', WindowWidth));
WriteLine();

ReadLine();