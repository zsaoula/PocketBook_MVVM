using PocketBook.ViewModelApp;
using ViewModelWrapper;

namespace PocketBook.Pages;

public partial class FilterPage : ContentPage
{
	public ManagerVM manager {  get; set; }

    public FilterPageVM filter { get; set; }
	public FilterPage(ManagerVM mgr)
	{
		this.manager = mgr;
        this.filter = new FilterPageVM(mgr);
       

        InitializeComponent();
        CollectionViewAuthors.ItemsSource = mgr.Books.Select(b => b.Key).ToList();
        BindingContext = this;
    }
}
