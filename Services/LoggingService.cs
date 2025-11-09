using System;
using System.IO;

namespace FontViewer.Services
{
    public enum LogLevel { Info, Warning, Error }

    public static class LoggingService
    {
        private static readonly object _lock = new();
        private static readonly string _logDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FontViewer", "Logs");
        private static readonly string _logFile = Path.Combine(_logDir, "FontViewer.log");

        public static event Action<string>? LogEmitted;

        public static void Log(string message, LogLevel level = LogLevel.Info, Exception? ex = null)
        {
            try
            {
                Directory.CreateDirectory(_logDir);
                var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}";
                if (ex != null)
                {
                    line += $" :: {ex.GetType().Name}: {ex.Message}";
                }

                lock (_lock)
                {
                    File.AppendAllText(_logFile, line + Environment.NewLine);
                }

                LogEmitted?.Invoke(line);
            }
            catch
            {
                // Evitar exceções de logging afetarem o app
            }
        }
    }
}