using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace CustomerSupportWPF.Converters
{
    /// <summary>
    /// Converts priority string to color
    /// </summary>
    public class PriorityColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string priority)
            {
                return priority switch
                {
                    "High" => new SolidColorBrush(Color.FromRgb(239, 68, 68)), // Red
                    "Medium" => new SolidColorBrush(Color.FromRgb(251, 191, 36)), // Amber
                    "Low" => new SolidColorBrush(Color.FromRgb(34, 197, 94)), // Green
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
