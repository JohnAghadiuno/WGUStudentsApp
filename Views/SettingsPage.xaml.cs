using WGUStudentsApp.ViewModels;

namespace WGUStudentsApp.Views;

public partial class SettingsPage : ContentPage
{
	public SettingsPage()
	{
		InitializeComponent(); 
		BindingContext = new SettingsViewModel();

    }
}