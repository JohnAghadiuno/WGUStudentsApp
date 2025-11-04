using WGUStudentsApp.Services;

namespace WGUStudentsApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            DependencyService.RegisterSingleton(async () => await DatabaseService.GetDatabaseAsync());
            MainPage = new AppShell();

        }

        //protected override Window CreateWindow(IActivationState? activationState)
        //{
        //    return new Window(new AppShell());
        //}
    }
}