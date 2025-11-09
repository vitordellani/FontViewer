using System;
using System.Globalization;
using System.Windows.Data;

namespace FontViewer.Converters
{
    public class BoolToIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var isSystem = value is bool b && b;
            return isSystem ? "🖥" : "👤";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}