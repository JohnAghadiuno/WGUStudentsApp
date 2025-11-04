using Plugin.LocalNotification;

namespace WGUStudentsApp.Services
{

    public static class NotificationService
    {
        public static void ScheduleNotification(string title, string message, DateTime notifyTime, int id)
        {
            LocalNotificationCenter.Current.Show(new NotificationRequest
            {
                NotificationId = id,
                Title = title,
                Description = message,
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = notifyTime
                }
            });
        }
    }
}
