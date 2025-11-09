using System;
using System.Windows;
using FontViewer.ViewModels;
using System.Windows.Interop;

namespace FontViewer
{
    public partial class MainWindow : Window
    {
        private const int WM_FONTCHANGE = 0x001D;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            var handle = new WindowInteropHelper(this).Handle;
            var source = HwndSource.FromHwnd(handle);
            source.AddHook(WndProc);
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_FONTCHANGE)
            {
                if (DataContext is MainViewModel vm)
                {
                    try { vm.RefreshFontsCommand.Execute(null); } catch { }
                }
            }
            return IntPtr.Zero;
        }
    }
}