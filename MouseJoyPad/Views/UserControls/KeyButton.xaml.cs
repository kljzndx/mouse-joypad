using MouseJoyPad.Models;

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

namespace MouseJoyPad.Views.UserControls
{
    /// <summary>
    /// KeyButton.xaml 的交互逻辑
    /// </summary>
    public partial class KeyButton : UserControl
    {
        private EventSimulator KeySimulator = EventSimulator.Create("MouseJoyPad");

        private Timer? _timer;
        private KeyInfo? _keyInfo;

        public KeyButton()
        {
            InitializeComponent();

            if (this.DataContext is KeyInfo keyInfo)
                _keyInfo = keyInfo;
        }

        private void UserControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is KeyInfo keyInfo)
                _keyInfo = keyInfo;
        }

        public void PressKey()
        {
            if (_keyInfo == null)
                return;

            if (_timer == null)
            {
                _timer = new Timer(s =>
                {
                    Dispatcher.BeginInvoke(() =>
                    {
                        foreach (var key in _keyInfo.Keys)
                            KeySimulator.SimulateKeyPress(key);
                    });
                }, null, 0, 20);
            }
        }

        public void ReleaseKey()
        {
            if (_keyInfo == null) return;

            if (_timer != null)
            {
                _timer.Dispose();
                _timer = null;

                foreach (var key in _keyInfo.Keys.Reverse<KeyCode>())
                    KeySimulator.SimulateKeyRelease(key);
            }
        }

        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            PressKey();
        }

        private void Grid_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                PressKey();
            }
        }

        private void Grid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ReleaseKey();
        }

        private void Grid_MouseLeave(object sender, MouseEventArgs e)
        {
            ReleaseKey();
        }
    }
}
