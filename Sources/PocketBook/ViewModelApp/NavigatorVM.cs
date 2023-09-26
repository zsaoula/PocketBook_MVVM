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

        public NavigatorVM() { 
            //NavigatorToBooksPageCommand = new ICommand(() => { (Application.Current as App).MainPage.Navigation });
        }
    }
}
