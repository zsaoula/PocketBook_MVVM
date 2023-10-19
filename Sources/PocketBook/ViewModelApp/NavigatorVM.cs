using PocketBook.Pages;
using PocketBook.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PocketBook.ViewModelApp
{
    public class NavigatorVM
    {
        public ICommand NavigatorToBooksPageCommand { get; set; }

        public ICommand NavigatorToLoanPageCommand { get; set; }

        public ICommand NavigatorToFilterPageCommand { get; set; }

        public ICommand NavigatorToScanMenuPageCommand { get; set; }

        public INavigation Navi => (App.Current as App).MainPage.Navigation;

        public NavigatorVM()
        {
            NavigatorToBooksPageCommand = new Command(async () => await Navi.PushAsync(new BookPage()));
            NavigatorToLoanPageCommand = new Command(async () => await Navi.PushAsync(new LoanPage()));
            NavigatorToFilterPageCommand = new Command(async () => await Navi.PushAsync(new FilterPage()));
            //NavigatorToScanMenuPageCommand = new Command(async () => await Navi.PushAsync(new ScanMenuView()));
        }
    }
}
