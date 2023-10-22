using Model;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Windows.Input;
using ToolKitMVVM_PocketBook;

namespace ViewModelWrapper
{
    public class ManagerVM : BaseViewModel<Manager>
    {
        //collections
        //public ReadOnlyObservableCollection<BookVM> Books { get; set; }

        //private readonly ObservableCollection<BookVM> books = new ObservableCollection<BookVM>();
        public ObservableCollection<IGrouping<string, BookVM>> Books { get; private set; } = new();

        public BookVM Book { get; private set; }

        //commands
        public ICommand GetBooksCommand { get; set; }


        public ICommand GetCurrentBookCommand { get; set; }

        public ICommand GetBooksByAuthorCommand { get; set; }

        public ICommand ChangeStatusCommand { get; set; }

        public int count { get; set; }
        public int index { get; set; }
        public long nbBooks { get; set; }
        public string title { get; set; }

        public ManagerVM(Manager model): base(model)
        {
            GetBooksCommand = new AsyncRelayCommand(GetBooks);
            GetCurrentBookCommand = new AsyncRelayCommand<BookVM>(SetCurrentBook);
            GetBooksByAuthorCommand = new AsyncRelayCommand<string>(GetBooksByAuthor);
            ChangeStatusCommand = new AsyncRelayCommand(ChangeStatus);

        }

        public ManagerVM(ILibraryManager libMgr, IUserLibraryManager userLibMgr) : this(new Manager(libMgr, userLibMgr)) { }

        private async Task GetBooks()
        {
            var result = await Model.GetBooksFromCollection(0, 100);
            var list = result.books.Select(b => new BookVM(b));
            this.nbBooks = result.count;
            this.Books = new ObservableCollection<IGrouping<string, BookVM>>(list.GroupBy(b => b.Author));

        }

        private async Task GetBooksByAuthor(string nameAuthor)
        {
            var result = await Model.GetBooksByAuthor(nameAuthor,0,100);
            var list = result.books.Select(b => new BookVM(b));
            this.nbBooks = result.count;
            this.Books = new ObservableCollection<IGrouping<string, BookVM>>(list.GroupBy(b => b.Author));

        }

        private async Task SetCurrentBook(BookVM book)
        {
            this.Book = book;

        }

        private async Task ChangeStatus()
        {
            switch(this.Book.Status)
            {
                case "Inconnu":
                    this.Book.Status = "Terminé";
                    break;
                case "Terminé":
                    this.Book.Status = "Lu"; break;
                case "Lu":
                    this.Book.Status = "Pas lu"; break;
                case "Pas lu":
                    this.Book.Status = "A lire"; break;
                case "A lire":
                    this.Book.Status = "Terminé"; break;
                default:
                    this.Book.Status = "Inconnu"; break;
            }

        }
    }
}