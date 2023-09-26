using System.Windows.Input;

namespace PocketBook.Views;

public partial class LibraryItemView : ContentView
{
    public static readonly BindableProperty IconProperty = BindableProperty.Create("Icon", typeof(string), typeof(LibraryItemView), null);
	public string Icon
    {
        get => GetValue(IconProperty) as string;
        set => SetValue(IconProperty, value);
    }

    public static readonly BindableProperty TextProperty = BindableProperty.Create("Text", typeof(string), typeof(LibraryItemView), null);
    public string Text
    {
        get => GetValue(TextProperty) as string;
        set => SetValue(TextProperty, value);
    }

    public static readonly BindableProperty CountProperty = BindableProperty.Create("Count", typeof(string), typeof(LibraryItemView), null);
    public string Count
    {
        get => GetValue(CountProperty) as string;
        set => SetValue(CountProperty, value);
    }

    public static readonly BindableProperty CommandProperty = BindableProperty.Create("Command", typeof(ICommand), typeof(LibraryItemView), null);

	public ICommand Command
    {
        get => GetValue(CommandProperty) as ICommand;
        set => SetValue(CommandProperty, value);
    }

    //public static readonly BindableProperty CommandParameter = BindableProperty.Create("CommandParameter", typeof(//TODO), typeof(LibraryItemView), null);
    public LibraryItemView()
	{
		InitializeComponent();
	}
}