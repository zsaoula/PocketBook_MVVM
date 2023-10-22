using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using ViewModelWrapper;

namespace PocketBook.ViewModelApp
{
    public class MyLibraryPageVM
    {
        public ICommand NavigatorToBooksPageCommand { get; set; }

        public ICommand NavigatorToFilterPageCommand { get; set; }

        public MyLibraryPageVM(NavigatorVM nav, ManagerVM managerVM) 
        {
            NavigatorToBooksPageCommand = new Command(execute: () =>
            {
                nav.NavigatorToBooksPageCommand.Execute(this);
                managerVM.GetBooksCommand.Execute(this);
            });

            NavigatorToFilterPageCommand = new Command(execute: () =>
            {
                nav.NavigatorToFilterPageCommand.Execute(this);
                managerVM.GetBooksCommand.Execute(this);
            });
        }

    }
}
