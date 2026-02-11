using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace CustomerSupportWPF.Converters
{
    /// <summary>
    /// Converts status string to color
    /// </summary>
    public class StatusColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status switch
                {
                    "Open" => new SolidColorBrush(Color.FromRgb(59, 130, 246)), // Blue
                    "InProgress" => new SolidColorBrush(Color.FromRgb(251, 191, 36)), // Amber
                    "Closed" => new SolidColorBrush(Color.FromRgb(34, 197, 94)), // Green
                    _ => new SolidColorBrush(Color.FromRgb(156, 163, 175)) // Gray
                };
            }
            return new SolidColorBrush(Color.FromRgb(156, 163, 175));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
