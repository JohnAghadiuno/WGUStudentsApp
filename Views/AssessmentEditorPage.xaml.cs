using WGUStudentsApp.ViewModels;

namespace WGUStudentsApp.Views;

public partial class AssessmentEditorPage : ContentPage
{
	public AssessmentEditorPage()
	{
		InitializeComponent();
        BindingContext = new AssessmentEditorViewModel();
    }
}