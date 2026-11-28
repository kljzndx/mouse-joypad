using CommunityToolkit.Mvvm.DependencyInjection;

using MouseJoyPad.Helpers;
using MouseJoyPad.Models;
using MouseJoyPad.Views;
using MouseJoyPad.Views.UserControls;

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

namespace MouseJoyPad
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MouseStickWindow? _mouseStickWindow;

        public MainWindow()
        {
            InitializeComponent();

            var settings = Ioc.Default.GetRequiredService<GlobalSettings>();

            var sz = MainLayoutShower.BuildLayout(settings.Layouts[settings.CurrentLayoutId]);
            this.Width = sz.Width + 12;
            this.Height = sz.Height + 72;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            WindowHelper.ApplyNoFocusStyle(this);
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
    }
}