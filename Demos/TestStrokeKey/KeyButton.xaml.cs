using SharpHook.Data;
using SharpHook.Simulation;

using System;
using System.Collections.Generic;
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

namespace TestStrokeKey
{
    /// <summary>
    /// KeyButton.xaml 的交互逻辑
    /// </summary>
    public partial class KeyButton : UserControl
    {
        private static EventSimulator keySimulator = EventSimulator.Create("TestApp");

        private Timer? _timer;

        public KeyButton()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            TbName.Text = ((KeyCode)this.DataContext).ToString();
        }

        private void Grid_MouseEnter(object sender, MouseEventArgs e)
        {
            _timer?.Dispose();

            _timer = new Timer(s =>
            {
                Dispatcher.BeginInvoke(() => keySimulator.SimulateKeyPress((KeyCode)this.DataContext));
            }, null, 0, 20);
            
        }

        private void Grid_MouseLeave(object sender, MouseEventArgs e)
        {
            _timer?.Dispose();
            keySimulator.SimulateKeyRelease((KeyCode)this.DataContext);
        }
    }
}
