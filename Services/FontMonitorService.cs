using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Timers;
using System.Windows.Media;

namespace FontViewer.Services
{
    public class FontMonitorService : IDisposable
    {
        private FileSystemWatcher? _systemWatcher;
        private FileSystemWatcher? _userWatcher;
        private readonly System.Timers.Timer _debounceTimer;
        private Action<FontChangeEvent>? _onChange;

        private static readonly string SystemFontsDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Fonts");
        private static readonly string UserFontsDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "Windows", "Fonts");

        private static readonly HashSet<string> AllowedExtensions = new(new[] { ".ttf", ".otf", ".ttc", ".otc" }, StringComparer.OrdinalIgnoreCase);

        public FontMonitorService()
        {
            _debounceTimer = new System.Timers.Timer(1000);
            _debounceTimer.AutoReset = false;
            _debounceTimer.Elapsed += (_, __) =>
            {
                try
                {
                    _onChange?.Invoke(new FontChangeEvent { ChangeType = FontChangeType.Changed });
                }
                catch (Exception ex)
                {
                    LoggingService.Log("Erro ao disparar atualização de fontes", LogLevel.Error, ex);
                }
            };
        }

        public void Start(Action<FontChangeEvent> onChange)
        {
            _onChange = onChange ?? throw new ArgumentNullException(nameof(onChange));

            try
            {
                if (Directory.Exists(SystemFontsDir))
                {
                    _systemWatcher = CreateWatcher(SystemFontsDir, isSystem: true);
                    LoggingService.Log($"Monitorando diretório de fontes do sistema: {SystemFontsDir}");
                }
                else
                {
                    LoggingService.Log($"Diretório de fontes do sistema não existe: {SystemFontsDir}", LogLevel.Warning);
                }
            }
            catch (Exception ex)
            {
                LoggingService.Log("Falha ao monitorar fontes do sistema", LogLevel.Error, ex);
            }

            try
            {
                if (Directory.Exists(UserFontsDir))
                {
                    _userWatcher = CreateWatcher(UserFontsDir, isSystem: false);
                    LoggingService.Log($"Monitorando diretório de fontes do usuário: {UserFontsDir}");
                }
                else
                {
                    LoggingService.Log($"Diretório de fontes do usuário não existe: {UserFontsDir}", LogLevel.Warning);
                }
            }
            catch (Exception ex)
            {
                LoggingService.Log("Falha ao monitorar fontes do usuário", LogLevel.Error, ex);
            }
        }

        private FileSystemWatcher CreateWatcher(string path, bool isSystem)
        {
            var watcher = new FileSystemWatcher(path)
            {
                IncludeSubdirectories = false,
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.CreationTime
            };

            watcher.Filter = "*.*"; // filtrar no evento por extensão
            watcher.Created += (_, e) => OnFsEvent(FontChangeType.Created, e.FullPath, isSystem);
            watcher.Deleted += (_, e) => OnFsEvent(FontChangeType.Deleted, e.FullPath, isSystem);
            watcher.Changed += (_, e) => OnFsEvent(FontChangeType.Changed, e.FullPath, isSystem);
            watcher.Renamed += (_, e) => OnFsRenamed(e.OldFullPath, e.FullPath, isSystem);

            watcher.Error += (_, e) => LoggingService.Log($"Erro no watcher de fontes (isSystem={isSystem}): {e.GetException()?.Message}", LogLevel.Error, e.GetException());

            watcher.EnableRaisingEvents = true;
            return watcher;
        }

        private void OnFsEvent(FontChangeType type, string path, bool isSystem)
        {
            try
            {
                var ext = Path.GetExtension(path);
                if (!AllowedExtensions.Contains(ext)) return;
                string name = TryGetFontNameFromFile(path) ?? Path.GetFileName(path);
                LoggingService.Log($"{(type == FontChangeType.Created ? "Nova fonte" : type == FontChangeType.Deleted ? "Fonte removida" : "Fonte alterada")}: '{name}' em {(isSystem ? "Sistema" : "Usuário")} ({path})", LogLevel.Info);
            }
            catch (Exception ex)
            {
                LoggingService.Log($"Erro ao processar evento de fonte ({type}) para {path}", LogLevel.Error, ex);
            }
            finally
            {
                DebounceRefresh();
            }
        }

        private void OnFsRenamed(string oldPath, string newPath, bool isSystem)
        {
            try
            {
                var ext = Path.GetExtension(newPath);
                if (!AllowedExtensions.Contains(ext)) return;
                string oldName = Path.GetFileName(oldPath);
                string newName = TryGetFontNameFromFile(newPath) ?? Path.GetFileName(newPath);
                LoggingService.Log($"Fonte renomeada: '{oldName}' -> '{newName}' em {(isSystem ? "Sistema" : "Usuário")} ({newPath})", LogLevel.Info);
            }
            catch (Exception ex)
            {
                LoggingService.Log($"Erro ao processar rename para {newPath}", LogLevel.Error, ex);
            }
            finally
            {
                DebounceRefresh();
            }
        }

        private void DebounceRefresh()
        {
            try
            {
                _debounceTimer.Stop();
                _debounceTimer.Start();
            }
            catch (Exception ex)
            {
                LoggingService.Log("Erro no debounce de atualização", LogLevel.Error, ex);
            }
        }

        private static string? TryGetFontNameFromFile(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                var uri = new Uri(path);
                var glyph = new GlyphTypeface(uri);
                var familyName = glyph.FamilyNames?.Values?.FirstOrDefault();
                return string.IsNullOrWhiteSpace(familyName) ? null : familyName;
            }
            catch (Exception ex)
            {
                LoggingService.Log($"Fonte inválida ou não suportada: {path}", LogLevel.Warning, ex);
                return null;
            }
        }

        public void Dispose()
        {
            try
            {
                if (_systemWatcher != null)
                {
                    _systemWatcher.EnableRaisingEvents = false;
                    _systemWatcher.Dispose();
                    _systemWatcher = null;
                }

                if (_userWatcher != null)
                {
                    _userWatcher.EnableRaisingEvents = false;
                    _userWatcher.Dispose();
                    _userWatcher = null;
                }

                _debounceTimer?.Dispose();
            }
            catch (Exception ex)
            {
                LoggingService.Log("Erro ao finalizar FontMonitorService", LogLevel.Error, ex);
            }
        }
    }
}