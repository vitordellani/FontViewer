namespace FontViewer
{
    public enum FontChangeType { Created, Deleted, Changed, Renamed, Error }

    public class FontChangeEvent
    {
        public FontChangeType ChangeType { get; set; }
        public string Path { get; set; } = string.Empty;
        public string? OldPath { get; set; }
        public bool IsSystem { get; set; }
        public System.Exception? Exception { get; set; }
    }
}