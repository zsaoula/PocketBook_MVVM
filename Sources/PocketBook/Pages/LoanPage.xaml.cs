namespace PocketBook.Pages;

public partial class LoanPage : ContentPage
{
	public List<Loan> Loans { get; set; }
	 = new List<Loan>()
	 {
		 new Loan { Author = "Scott Snyder", Title = "The Wake", Loaner="Antoine" },
		 new Loan { Author = "James S.A. Corey", Title = "L'éveil du Léviathan", Loaner="Audrey" },
		 new Loan { Author = "James S.A. Corey", Title = "La Guerre de Caliban", Loaner="Audrey" },
		 new Loan { Author = "James S.A. Corey", Title = "Les feux de Cibola", Loaner="Audrey" },
		 new Loan { Author = "Frank Herbert", Title = "Dune", Loaner="Verònica" },
	 };

	public IEnumerable<IGrouping<string, Loan>> GroupedLoans => Loans.GroupBy(b => b.Loaner).OrderBy(group => group.Key);


	public LoanPage()
	{
		InitializeComponent();
		BindingContext = this;
	}
}

public class Loan
{
	public string Loaner { get; set; }
	public string Author { get; set; }
	public string Title { get; set; }
}