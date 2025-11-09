using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace FontViewer.Services
{
    public static class FontService
    {
        public static List<FontItem> GetInstalledFonts()
        {
            var result = new List<FontItem>();
            var names = new HashSet<string>(StringComparer.CurrentCultureIgnoreCase);

            // Diretório de fontes por usuário
            var localFontsDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Microsoft", "Windows", "Fonts").ToLowerInvariant();

            // Diretório de fontes do sistema
            var systemFontsDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                "Fonts");

            // 1) Usar WPF/DirectWrite como fonte principal (inclui fontes por usuário)
            foreach (var wpfFamily in Fonts.SystemFontFamilies)
            {
                var item = CreateItemFromFamily(wpfFamily, localFontsDir);
                if (names.Add(item.Name))
                {
                    result.Add(item);
                }
            }

            // 1b) Acrescentar famílias diretamente dos diretórios (força leitura de arquivos atuais)
            try
            {
                foreach (var fam in Fonts.GetFontFamilies(systemFontsDir))
                {
                    var item = CreateItemFromFamily(fam, localFontsDir);
                    if (names.Add(item.Name))
                    {
                        result.Add(item);
                    }
                }

                if (Directory.Exists(systemFontsDir))
                {
                    // já coberto pelo GetFontFamilies acima
                }

                var userFontsDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Microsoft", "Windows", "Fonts");
                if (Directory.Exists(userFontsDir))
                {
                    foreach (var fam in Fonts.GetFontFamilies(userFontsDir))
                    {
                        var item = CreateItemFromFamily(fam, localFontsDir);
                        if (names.Add(item.Name))
                        {
                            result.Add(item);
                        }
                    }
                }

                // 1c) Enumerar diretamente arquivos de fonte (escapa caches), sistema e usuário
                if (Directory.Exists(systemFontsDir))
                {
                    foreach (var item in EnumerateFontFilesFromDirectory(systemFontsDir, localFontsDir))
                    {
                        if (names.Add(item.Name)) result.Add(item);
                    }
                }
                if (Directory.Exists(userFontsDir))
                {
                    foreach (var item in EnumerateFontFilesFromDirectory(userFontsDir, localFontsDir))
                    {
                        if (names.Add(item.Name)) result.Add(item);
                    }
                }
            }
            catch
            {
                // Ignorar problemas ao enumerar diretórios; fallback já cobre
            }

            // 2) Complementar com GDI (InstalledFontCollection) para cobrir eventuais lacunas
            try
            {
                using var installed = new InstalledFontCollection();
                foreach (var gdiFamily in installed.Families)
                {
                    var name = gdiFamily.Name;
                    if (!names.Contains(name))
                    {
                        var item = CreateItemFromFamily(new FontFamily(name), localFontsDir);
                        if (names.Add(item.Name))
                        {
                            result.Add(item);
                        }
                    }
                }
            }
            catch
            {
                // Ignorar erros do GDI, WPF já cobre principal
            }

            // ordem alfabética
            return result
                .OrderBy(f => f.Name, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }

        private static IEnumerable<FontItem> EnumerateFontFilesFromDirectory(string dir, string localFontsDirLower)
        {
            var items = new List<FontItem>();
            try
            {
                var allowed = new HashSet<string>(new[] { ".ttf", ".otf", ".ttc", ".otc" }, StringComparer.OrdinalIgnoreCase);
                foreach (var file in Directory.EnumerateFiles(dir))
                {
                    var ext = Path.GetExtension(file);
                    if (!allowed.Contains(ext)) continue;

                    try
                    {
                        var uri = new Uri(file);
                        var glyph = new GlyphTypeface(uri);
                        var familyName = glyph.FamilyNames?.Values?.FirstOrDefault();
                        if (string.IsNullOrWhiteSpace(familyName)) continue;

                        FontFamily ff;
                        try
                        {
                            var baseUri = new Uri(Path.GetDirectoryName(file) + Path.DirectorySeparatorChar, UriKind.Absolute);
                            ff = new FontFamily(baseUri, $"./#{familyName}");
                        }
                        catch
                        {
                            ff = new FontFamily(familyName);
                        }

                        // classificar origem
                        var pathLower = file.Replace('/', '\\').ToLowerInvariant();
                        bool isSystem = pathLower.Contains("\\windows\\fonts") || !pathLower.Contains(localFontsDirLower);

                        items.Add(new FontItem
                        {
                            Name = familyName,
                            FontFamily = ff,
                            IsSystemFont = isSystem,
                            FilePath = file
                        });
                    }
                    catch
                    {
                        // ignorar arquivos inválidos/sem suporte
                    }
                }
            }
            catch
            {
                // ignorar erros de leitura do diretório
            }

            return items;
        }

        private static FontItem CreateItemFromFamily(FontFamily wpfFamily, string localFontsDirLower)
        {
            var name = wpfFamily.Source;
            bool isSystem = true; // padrão: sistema
            string? filePath = null;

            try
            {
                var typeface = new Typeface(wpfFamily, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
                if (typeface.TryGetGlyphTypeface(out var glyph))
                {
                    var uri = glyph.FontUri;
                    filePath = uri.IsFile ? uri.LocalPath : uri.ToString();
                    var pathLower = (filePath ?? string.Empty).Replace('/', '\\').ToLowerInvariant();

                    if (pathLower.Contains("\\windows\\fonts"))
                        isSystem = true;
                    else if (!string.IsNullOrEmpty(localFontsDirLower) && pathLower.Contains(localFontsDirLower))
                        isSystem = false; // usuário
                }
            }
            catch
            {
                // manter defaults e ainda incluir a família
            }

            return new FontItem
            {
                Name = name,
                FontFamily = wpfFamily,
                IsSystemFont = isSystem,
                FilePath = filePath
            };
        }
    }
}