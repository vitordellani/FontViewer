using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FontViewer.Services
{
    public static class PngExportService
    {
        public static void ExportFrameworkElementAsPng(FrameworkElement element)
        {
            if (element == null) return;

            // Garantir medição
            element.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            element.Arrange(new Rect(element.DesiredSize));
            element.UpdateLayout();

            var width = (int)Math.Max(1, element.ActualWidth);
            var height = (int)Math.Max(1, element.ActualHeight);

            var rtb = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(element);

            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(rtb));

            var sfd = new SaveFileDialog
            {
                Title = "Exportar pré-visualização como PNG",
                Filter = "Imagem PNG (*.png)|*.png",
                FileName = "preview.png"
            };

            if (sfd.ShowDialog() == true)
            {
                using var fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write);
                encoder.Save(fs);
            }
        }
    }
}