using MouseJoyPad.Helpers;
using MouseJoyPad.Models;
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
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            WindowHelper.ApplyNoFocusStyle(this);
        }
    }
}