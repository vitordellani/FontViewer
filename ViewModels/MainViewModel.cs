using FontViewer.Commands;
using FontViewer.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace FontViewer.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly FontMonitorService _fontMonitor;

        private ObservableCollection<FontItem> _fonts = new();
        public ObservableCollection<FontItem> Fonts
        {
            get => _fonts;
            set => SetProperty(ref _fonts, value);
        }

        private ICollectionView _filteredFonts;
        public ICollectionView FilteredFonts
        {
            get => _filteredFonts;
            private set => SetProperty(ref _filteredFonts, value);
        }

        private FontItem? _selectedFont;
        public FontItem? SelectedFont
        {
            get => _selectedFont;
            set => SetProperty(ref _selectedFont, value);
        }

        private string _fontSearchQuery = string.Empty;
        public string FontSearchQuery
        {
            get => _fontSearchQuery;
            set
            {
                SetProperty(ref _fontSearchQuery, value);
                _filteredFonts?.Refresh();
            }
        }

        private string _previewText = "Aa Bb Cc 123 — Pré-visualização";
        public string PreviewText
        {
            get => _previewText;
            set => SetProperty(ref _previewText, value);
        }

        private double _previewFontSize = 32;
        public double PreviewFontSize
        {
            get => _previewFontSize;
            set => SetProperty(ref _previewFontSize, value);
        }

        private bool _isBold;
        public bool IsBold
        {
            get => _isBold;
            set => SetProperty(ref _isBold, value);
        }

        private bool _isItalic;
        public bool IsItalic
        {
            get => _isItalic;
            set => SetProperty(ref _isItalic, value);
        }

        private bool _isDarkBackground;
        public bool IsDarkBackground
        {
            get => _isDarkBackground;
            set => SetProperty(ref _isDarkBackground, value);
        }

        private NamedColor _selectedColor = new NamedColor { Name = "Preto", Brush = Brushes.Black };
        public NamedColor SelectedColor
        {
            get => _selectedColor;
            set => SetProperty(ref _selectedColor, value);
        }

        public ObservableCollection<NamedColor> AvailableColors { get; } = new()
        {
            new NamedColor { Name = "Preto", Brush = Brushes.Black },
            new NamedColor { Name = "Cinza", Brush = Brushes.Gray },
            new NamedColor { Name = "Branco", Brush = Brushes.White },
            new NamedColor { Name = "Vermelho", Brush = Brushes.Red },
            new NamedColor { Name = "Verde", Brush = Brushes.Green },
            new NamedColor { Name = "Azul", Brush = Brushes.Blue },
            new NamedColor { Name = "Laranja", Brush = Brushes.Orange },
            new NamedColor { Name = "Roxo", Brush = Brushes.Purple }
        };

        public RelayCommand CopyFontNameCommand { get; }
        public RelayCommand ExportPngCommand { get; }
        public RelayCommand RefreshFontsCommand { get; }

        public MainViewModel()
        {
            // carregar fontes
            var fonts = FontService.GetInstalledFonts();
            Fonts = new ObservableCollection<FontItem>(fonts);

            FilteredFonts = CollectionViewSource.GetDefaultView(Fonts);
            FilteredFonts.SortDescriptions.Add(new SortDescription(nameof(FontItem.Name), ListSortDirection.Ascending));
            FilteredFonts.Filter = FilterFont;

            SelectedFont = Fonts.FirstOrDefault();

            CopyFontNameCommand = new RelayCommand(param =>
            {
                var item = param as FontItem ?? SelectedFont;
                if (item != null)
                {
                    try { Clipboard.SetText(item.Name); } catch { }
                }
            });

            ExportPngCommand = new RelayCommand(param =>
            {
                if (param is FrameworkElement fe)
                {
                    try { PngExportService.ExportFrameworkElementAsPng(fe); } catch { }
                }
            });

            RefreshFontsCommand = new RelayCommand(_ => RefreshFonts());

            // Monitoramento em tempo real de fontes
            _fontMonitor = new FontMonitorService();
            _fontMonitor.Start(ev =>
            {
                try
                {
                    // Atualizar no thread de UI
                    Application.Current.Dispatcher.InvokeAsync(() => RefreshFonts());
                }
                catch (Exception ex)
                {
                    LoggingService.Log("Erro ao aplicar atualização dinâmica de fontes", LogLevel.Error, ex);
                }
            });
        }

        private bool FilterFont(object obj)
        {
            if (obj is not FontItem item) return false;
            if (string.IsNullOrWhiteSpace(_fontSearchQuery)) return true;
            return item.Name.Contains(_fontSearchQuery, StringComparison.CurrentCultureIgnoreCase);
        }

        private void RefreshFonts()
        {
            var prevName = SelectedFont?.Name;
            var fonts = FontService.GetInstalledFonts();
            Fonts = new ObservableCollection<FontItem>(fonts);

            FilteredFonts = CollectionViewSource.GetDefaultView(Fonts);
            FilteredFonts.SortDescriptions.Clear();
            FilteredFonts.SortDescriptions.Add(new SortDescription(nameof(FontItem.Name), ListSortDirection.Ascending));
            FilteredFonts.Filter = FilterFont;
            FilteredFonts.Refresh();

            if (!string.IsNullOrWhiteSpace(prevName))
            {
                SelectedFont = Fonts.FirstOrDefault(f => string.Equals(f.Name, prevName, StringComparison.CurrentCultureIgnoreCase))
                                ?? Fonts.FirstOrDefault();
            }
            else
            {
                SelectedFont = Fonts.FirstOrDefault();
            }

            LoggingService.Log($"Lista de fontes atualizada. Total: {Fonts.Count}");
        }
    }
}