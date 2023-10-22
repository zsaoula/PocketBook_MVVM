using ViewModelWrapper;

namespace PocketBook.Pages;

public partial class BookPage : ContentPage
{
	public ManagerVM mgr { get; set; }
	public BookPage(ManagerVM manager)
	{
		this.mgr = manager;
		InitializeComponent();
        BindingContext = this;
    }
}
