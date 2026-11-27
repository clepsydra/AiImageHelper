using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using AiImageHelper.Config;

namespace AiImageHelper
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MainViewModel viewModel;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
            viewModel = new MainViewModel(BringToTop);
            this.DataContext = viewModel;            
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await viewModel.Initialize();
            this.PreviewKeyDown += MainWindow_PreviewKeyDown;
            hwnd = new WindowInteropHelper(this).EnsureHandle();
        }

        private async void MainWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            await this.viewModel.KeyPressed(e);
        }

        private void KeepOnTopClicked(object sender, MouseButtonEventArgs e)
        {
            viewModel.ChangeKeepOnTop();
        }

        private nint hwnd;

        private void BringToTop()
        {
            Dispatcher.Invoke(() =>
            {
                var hwndForground = GetForegroundWindow();
                if (hwnd == hwndForground)
                {
                    return;
                }

                var threadId1 = GetWindowThreadProcessId(hwndForground, IntPtr.Zero);
                var threadId2 = GetWindowThreadProcessId(hwnd, IntPtr.Zero);

                if (threadId1 != threadId2)
                {
                    AttachThreadInput(threadId1, threadId2, true);
                    SetForegroundWindow(hwnd);
                    AttachThreadInput(threadId1, threadId2, false);
                }
                else
                    SetForegroundWindow(hwnd);

            });
        }

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, IntPtr ProcessId);

        [DllImport("user32.dll")]
        public static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

        private async void ConfigureClicked(object sender, MouseButtonEventArgs e)
        {
            await this.viewModel.OpenConfiguration();
        }
    }
}