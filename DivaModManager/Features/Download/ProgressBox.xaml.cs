using DivaModManager.Common.Helpers;
using System;
using System.ComponentModel;
using System.Threading;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace DivaModManager
{
    /// <summary>
    /// Interaction logic for ProgressBox.xaml
    /// </summary>
    public partial class ProgressBox : Window
    {
        private CancellationTokenSource cancellationTokenSource;
        public bool finished = false;
        public ProgressBox(CancellationTokenSource cancellationTokenSource)
        {
            InitializeComponent();
            this.cancellationTokenSource = cancellationTokenSource;
        }

        private void ProgressBar_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {

        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            cancellationTokenSource.Cancel();
        }
        private void ProgressBox_SourceInitialized(object? sender, EventArgs e)
        {
            var hwnd = new WindowInteropHelper(this).Handle;

            SolidColorBrush brush = new SolidColorBrush(Color.FromRgb(20, 20, 20));
            WindowHelper.SetTitleBarColorFromBrush(hwnd, brush);
        }
    }
}
