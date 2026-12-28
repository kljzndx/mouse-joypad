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
            this.Height = e.LayoutSize.Height + 100;
        }

        private void Select_Layout_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ((GlobalSettings)DataContext).Save();
        }

        private void Btn_Config_Click(object sender, RoutedEventArgs e)
        {
            this.Topmost = false;
            new ConfigWindow((GlobalSettings)DataContext).ShowDialog();
            this.Topmost = true;
        }
    }
}