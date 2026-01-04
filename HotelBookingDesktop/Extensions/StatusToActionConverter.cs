using System;
using System.Globalization;
using System.Windows.Data;

namespace HotelBookingDesktop.Extensions
{
    public class StatusToActionConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isAvailable)
                return isAvailable ? "🚫 Disable" : "✅ Enable";
            return "Unknown";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
