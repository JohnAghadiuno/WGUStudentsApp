using Microsoft.VisualStudio.PlatformUI;
using Plugin.LocalNotification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WGUStudentsApp.Models;
using WGUStudentsApp.Services;

namespace WGUStudentsApp.ViewModels
{
    public class SettingsViewModel : ObservableObject
    {
        private bool _notificationsEnabled = true;
        public bool NotificationsEnabled
        {
            get => _notificationsEnabled;
            set
            {
                SetProperty(ref _notificationsEnabled, value);
                NotificationStatusText = value ? "Notifications are enabled." : "Notifications are disabled.";
            }
        }

        private string _notificationStatusText = "Notifications are enabled.";
        public string NotificationStatusText
        {
            get => _notificationStatusText;
            set => SetProperty(ref _notificationStatusText, value);
        }

        public Command ClearAllNotificationsCommand => new(() =>
        {
            LocalNotificationCenter.Current.CancelAll();
            Application.Current.MainPage.DisplayAlert("Notifications", "All alerts have been cleared.", "OK");
        });

        public Command ResetAllDataCommand => new(async () =>
        {
            bool confirm = await Application.Current.MainPage.DisplayAlert("Reset Data", "Are you sure you want to delete all terms, courses, and assessments?", "Yes", "Cancel");
            if (!confirm) return;

            var db = await DatabaseService.GetDatabaseAsync();
            await db.DeleteAllAsync<AcademicTerm>();
            await db.DeleteAllAsync<AcademicCourse>();
            await db.DeleteAllAsync<CourseAssessment>();

            await Application.Current.MainPage.DisplayAlert("Reset Complete", "All academic data has been cleared.", "OK");
        });
    }
}
