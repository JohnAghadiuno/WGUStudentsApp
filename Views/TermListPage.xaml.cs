using WGUStudentsApp.ViewModels;

namespace WGUStudentsApp.Views;

public partial class TermListPage : ContentPage
{
	public TermListPage()
	{
        InitializeComponent();
        BindingContext = new TermListViewModel();


    }

}