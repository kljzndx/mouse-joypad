using CommunityToolkit.Mvvm.DependencyInjection;

using MouseJoypad.Helpers;
using MouseJoypad.Models;
using MouseJoypad.Views.UserControls;

using SharpHook.Data;

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MouseJoypad.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MouseStickWindow? _mouseStickWindow;

        public MainWindow(GlobalSettings settings)
        {
            this.DataContext = settings;

            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            WindowHelper.ApplyNoFocusStyle(this);
        }

        private void MainLayoutShower_LayoutBuilded(object sender, LayoutBuildedEventArgs e)
        {
            this.Width = e.LayoutSize.Width + 12;
            this.Height = e.LayoutSize.Height + 72;
        }

        private void Option_HoverMode_Checked(object sender, RoutedEventArgs e)
        {
            if (_mouseStickWindow != null)
                return;


            _mouseStickWindow = new();
            _mouseStickWindow.Show();
            _mouseStickWindow.Hide();
        }

        private void Option_HoverMode_Unchecked(object sender, RoutedEventArgs e)
        {
            _mouseStickWindow?.Close();
            _mouseStickWindow = null;
        }

        private void Btn_Config_Click(object sender, RoutedEventArgs e)
        {
            this.Topmost = false;
            new ConfigWindow((GlobalSettings)DataContext).ShowDialog();
            this.Topmost = true;
        }
    }
}