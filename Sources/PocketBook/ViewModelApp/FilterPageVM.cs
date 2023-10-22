using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using ViewModelWrapper;
using ToolKitMVVM_PocketBook;

namespace PocketBook.ViewModelApp
{
    public class FilterPageVM
    {
        public ManagerVM mgr { get; set; }

        public NavigatorVM nav { get; set; }
        public ICommand GetBooksByAuthorCommand { get; set; }

        public FilterPageVM(ManagerVM managerVM)
        {

            this.nav = new NavigatorVM(managerVM);
            this.mgr = managerVM;

            GetBooksByAuthorCommand = new RelayCommand<string>(BooksPage);


        }

        private void BooksPage(string author)
        {

            mgr.GetBooksByAuthorCommand.Execute(author);
            nav.NavigatorToBooksPageCommand.Execute(this);

        }
    }
}
