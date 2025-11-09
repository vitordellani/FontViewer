using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace FontViewer.Converters
{
    public class BoolToBrushConverter : IValueConverter
    {
        public Brush TrueBrush { get; set; } = Brushes.DodgerBlue; // ícone sistema
        public Brush FalseBrush { get; set; } = Brushes.MediumSeaGreen; // ícone usuário

        public Brush BackgroundTrueBrush { get; set; } = Brushes.Black; // fundo escuro
        public Brush BackgroundFalseBrush { get; set; } = Brushes.White; // fundo claro

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var isTrue = value is bool b && b;
            var isBackground = string.Equals(parameter as string, "Background", StringComparison.OrdinalIgnoreCase);

            if (isBackground)
            {
                return isTrue ? BackgroundTrueBrush : BackgroundFalseBrush;
            }

            return isTrue ? TrueBrush : FalseBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}