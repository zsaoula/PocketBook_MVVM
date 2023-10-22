using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using ToolKitMVVM_PocketBook;
using ViewModelWrapper;

namespace PocketBook.ViewModelApp
{
    public class BooksPageVM
    {
        public ManagerVM mgr {  get; set; }

        public NavigatorVM nav { get; set; }
        public ICommand LoadBook { get; set; }

        public BooksPageVM(ManagerVM managerVM)
        {

            this.nav = new NavigatorVM(managerVM);
            this.mgr = managerVM;

            LoadBook = new RelayCommand<BookVM>(BookPage);

         
        }

        private void BookPage(BookVM book)
        {

            mgr.GetCurrentBookCommand.Execute(book);
            nav.NavigatorToBookPageCommand.Execute(this);

        }
    }
}
