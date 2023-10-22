using PocketBook.ViewModelApp;
using ViewModelWrapper;

namespace PocketBook.Pages;

public partial class MyLibraryPage : ContentPage
{
	public NavigatorVM Navigator { get; private set; }

	public MyLibraryPageVM LibraryPageVM {  get; private set; }
	public MyLibraryPage(ManagerVM manager)
	{
		this.Navigator = new NavigatorVM(manager);
		this.LibraryPageVM = new MyLibraryPageVM(this.Navigator, manager);
		InitializeComponent();
		BindingContext = this;
	}
}
