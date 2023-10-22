using PocketBook.ViewModelApp;
using ViewModelWrapper;

namespace PocketBook.Pages;

public partial class BooksPage : ContentPage
{
    public ManagerVM managerVM { get; set; }

    public BooksPageVM booksPageVM { get; set; }
    public List<Book> Books { get; set; }
     = new List<Book>()
     {
         new Book { Author = "Alain Damasio", Title = "La horde du contrevent" },
         new Book { Author = "Alain Damasio", Title = "La zone du dehors" },
         new Book { Author = "Frank Herbert", Title = "Dune" },
         new Book { Author = "Frank Herbert", Title = "Le messie de Dune" },
         new Book { Author = "Frank Herbert", Title = "Les enfants de Dune" },
         new Book { Author = "Frank Herbert", Title = "L'Empereur-Dieu de Dune" },
         new Book { Author = "Frank Herbert", Title = "Les Hérétiques de Dune" },
         new Book { Author = "Frank Herbert", Title = "La Maison des Mères" },
         new Book { Author = "Alexandre Dumas", Title = "Les Trois Mousquetaires" },
         new Book { Author = "Alexandre Dumas", Title = "Vingt Ans Après" },
         new Book { Author = "Alexandre Dumas", Title = "Le Vicomte de Bragelonne" },
         new Book { Author = "Alexandre Dumas", Title = "La Reine Margot" },
         new Book { Author = "Alexandre Dumas", Title = "La Dame de Monsoreau" },
         new Book { Author = "Alexandre Dumas", Title = "La Quarante-Cinq" },
         new Book { Author = "Alexandre Dumas", Title = "Les Mohicans de Paris" },
         new Book { Author = "Victor Hugo", Title = "Notre-Dame de Paris" },
         new Book { Author = "Victor Hugo", Title = "Les Misérables" },
     };

    public IEnumerable<IGrouping<string, Book>> GroupedBooks => Books.GroupBy(b => b.Author).OrderBy(group => group.Key);

    public BooksPage(ManagerVM managerVM)
    {
        this.managerVM = managerVM;
        this.booksPageVM = new BooksPageVM(managerVM);
        InitializeComponent();
        BindingContext = this;
        
    }
}

public class Book
{
    public string Author { get; set; }
    public string Title { get; set; }
}
