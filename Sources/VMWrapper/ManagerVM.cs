using Model;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Windows.Input;
using ToolKitMVVM_PocketBook;

namespace ViewModelWrapper
{
    public class ManagerVM : BaseViewModel<Manager>
    {
        public ReadOnlyObservableCollection<BookVM> Books { get; set; }

        private readonly ObservableCollection<BookVM> books = new ObservableCollection<BookVM>();

        public RelayCommand<string> GetBooksCommand { get; set; }

        public int count { get; set; }
        public int index { get; set; }
        public string title { get; set; }

        public ManagerVM(Manager model)
        {
            GetBooksCommand = new RelayCommand<string>(() => this.Books = (ReadOnlyObservableCollection<BookVM>)model.GetBooksByTitle(this.title, this.index, this.count).Result.books.Select(book => new BookVM()));
            GetBooksCommand.Execute(this);
            Books = new ReadOnlyObservableCollection<BookVM>(books);

            //GetBooksCommand = new Command(() => this.booksVM = this.manager.GetBooksByTitle(this.title,this.index,this.count).Result.books.Select(book => new BookVM(book)));
         
        }
    }
}