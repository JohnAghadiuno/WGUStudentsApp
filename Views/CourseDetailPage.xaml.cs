using WGUStudentsApp.ViewModels;

namespace WGUStudentsApp.Views;

public partial class CourseDetailPage : ContentPage
{
	public CourseDetailPage()
	{
		InitializeComponent();
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is CourseDetailViewModel vm)
        {
            await vm.LoadAssessmentsAsync();
        }
    }


}