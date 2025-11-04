using Microsoft.VisualStudio.PlatformUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WGUStudentsApp.ViewModels
{
    public class MainPageViewModel : ObservableObject
    {
        public Command NavigateToTermsCommand => new(async () =>
            await Shell.Current.GoToAsync("term-list"));

        public Command NavigateToAddTermCommand => new(async () =>
            await Shell.Current.GoToAsync("term-list")); // Add logic to pre-fill new term if needed

        public Command NavigateToCourseSummaryCommand => new(async () =>
            await Shell.Current.GoToAsync("course-detail")); // Could be routed to a summary view

        public Command NavigateToAssessmentOverviewCommand => new(async () =>
            await Shell.Current.GoToAsync("assessment-editor")); // Or a dashboard page

        public Command NavigateToSettingsCommand => new(async () =>
            await Shell.Current.GoToAsync("settings")); // Scaffold settings page later
    }
}
