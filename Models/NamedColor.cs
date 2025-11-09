using System.Windows.Media;

namespace FontViewer
{
    public class NamedColor
    {
        public string Name { get; set; } = string.Empty;
        public SolidColorBrush Brush { get; set; } = Brushes.Black;

        public override string ToString() => Name;
    }
}