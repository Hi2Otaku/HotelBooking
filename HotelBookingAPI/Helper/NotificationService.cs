namespace HotelBookingAPI.Helper
{
    public class NotificationService
    {
        private static readonly Dictionary<string, string> _notifications = new()
        {
            { "NOTI01", "Your room <b>{0}</b> has been booked on <i>{1}</i>." },
            { "NOTI02", "Test notification for <b>{0}</b>" },
        };

        public static string GetNotification(string code, params object[] args)
        {
            if (_notifications.TryGetValue(code, out string? template))
            {
                return string.Format(template, args);
            }
            return "<b style='color: red;'>Notification not found</b>";
        }

        //string notificationHtml = NotificationService.GetNotificationHtml("NOTI01", "Deluxe room",  "20/02/2025");
    }
}
