using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace CustomerSupportWPF.Converters
{
    /// <summary>
    /// Converts boolean to Visibility
    /// </summary>
    public class BooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool boolValue = false;

            if (value is bool b)
            {
                boolValue = b;
            }
            else if (value is string str)
            {
                boolValue = !string.IsNullOrEmpty(str);
            }
            else if (value is int i)
            {
                boolValue = i > 0;
            }
            else if (value != null)
            {
                boolValue = true;
            }

            bool invert = parameter?.ToString() == "Invert";
            return (boolValue ^ invert) ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility visibility)
            {
                bool invert = parameter?.ToString() == "Invert";
                return (visibility == Visibility.Visible) ^ invert;
            }
            return false;
        }
    }
}
