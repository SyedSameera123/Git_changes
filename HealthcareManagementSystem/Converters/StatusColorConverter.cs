using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace HealthcareManagementSystem.Converters
{
    public class StatusColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                switch (status.ToLower())
                {
                    case "scheduled":
                    case "pending":
                        return new SolidColorBrush(Colors.Orange);
                    case "completed":
                    case "paid":
                        return new SolidColorBrush(Colors.Green);
                    case "cancelled":
                    case "overdue":
                        return new SolidColorBrush(Colors.Red);
                    default:
                        return new SolidColorBrush(Colors.Gray);
                }
            }
            return new SolidColorBrush(Colors.Gray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}