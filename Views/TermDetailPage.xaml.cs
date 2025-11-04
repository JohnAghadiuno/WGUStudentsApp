using WGUStudentsApp.Models;
using WGUStudentsApp.ViewModels;

namespace WGUStudentsApp.Views;

[QueryProperty(nameof(SelectedTerm), "SelectedTerm")]
public partial class TermDetailPage : ContentPage
{
    public AcademicTerm SelectedTerm { get; set; }

    public TermDetailPage()
    {
        InitializeComponent();
        BindingContext = new TermDetailViewModel();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is TermDetailViewModel vm)
        {
            vm.SelectedTerm = SelectedTerm;
            await vm.LoadCoursesAsync();
        }
    }
}