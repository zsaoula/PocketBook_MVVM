using PocketBook.ViewModelApp;

namespace PocketBook.Pages;

public partial class MyLibraryPage : ContentPage
{
	public NavigatorVM Navigator { get; private set; }

	public MyLibraryPageVM LibraryPageVM {  get; private set; }
	public MyLibraryPage(NavigatorVM navigator)
	{
		this.Navigator = navigator;
		InitializeComponent();
		BindingContext = this;
	}
}
