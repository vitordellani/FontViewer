using System.Windows.Media;

namespace FontViewer
{
    public class FontItem
    {
        public string Name { get; set; } = string.Empty;
        public FontFamily FontFamily { get; set; } = new FontFamily("Segoe UI");
        public bool IsSystemFont { get; set; }
        public string? FilePath { get; set; }
    }
}