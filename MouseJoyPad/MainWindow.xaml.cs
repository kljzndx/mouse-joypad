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

            List<KeyInfo> dpad1Keys = new()
            {
                new KeyInfo("W", [KeyCode.VcW]),
                new KeyInfo("S", [KeyCode.VcS]),
                new KeyInfo("A", [KeyCode.VcA]),
                new KeyInfo("D", [KeyCode.VcD]),
            };
            Dpad_1.DataContext = dpad1Keys;

            List<KeyInfo> mainFuncKeys = new()
            {
                new KeyInfo("A (J)", [KeyCode.VcJ]),
                new KeyInfo("B (K)", [KeyCode.VcK]),
                new KeyInfo("X (L)", [KeyCode.VcL]),
                new KeyInfo("Y (O)", [KeyCode.VcO]),
            };

            for (int i = 0; i < mainFuncKeys.Count; i++)
                ((KeyButton)Grid_MainFuncKeys.Children[i]).DataContext = mainFuncKeys[i];

            List<KeyInfo> effectKeys_L = new()
            {
                new("1", [KeyCode.Vc1]),
                new("2", [KeyCode.Vc2]),
                new("3", [KeyCode.Vc3]),
            };
            List<KeyInfo> effectKeys_R = new()
            {
                new("4", [KeyCode.Vc4]),
                new("5", [KeyCode.Vc5]),
                new("6", [KeyCode.Vc6]),
            };

            for (int i = 0; i < 3; i++)
            {
                ((KeyButton)Pad_LeftEffectKeys.Children[i]).DataContext = effectKeys_L[i];
                ((KeyButton)Pad_RightEffectKeys.Children[i]).DataContext = effectKeys_R[i];
            }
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