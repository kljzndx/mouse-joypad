using CommunityToolkit.Mvvm.DependencyInjection;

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
        private const int PRESS_TICK = 30;
        private const int LONG_PRESS_DELAY = 500;

        private EventSimulator KeySimulator = EventSimulator.Create("MouseJoyPad");

        private bool _isPersistence;
        private Timer? _timerShortPress;
        private Timer? _timerLongPress;
        private KeyInfo? _keyInfo;

        private bool _hoverModeEnabled;

        public KeyButton()
        {
            InitializeComponent();
            BindStyle();
            BindInfo();
        }

        private void BindStyle()
        {
            var settings = Ioc.Default.GetRequiredService<GlobalSettings>();

            Grid_Root.Width = settings.KeyUiWidth;
            Grid_Root.Height = settings.KeyUiHeight;
            TbName.FontSize = settings.KeyUiFontSize;

            settings.PropertyChanged += (s, e) =>
            {
                if (s is not GlobalSettings st)
                    throw new Exception("KeyUi设置 关联失败");

                if (e.PropertyName == nameof(st.KeyUiWidth))
                    Grid_Root.Width = st.KeyUiWidth;
                if (e.PropertyName == nameof(st.KeyUiHeight))
                    Grid_Root.Height = st.KeyUiHeight;
                if (e.PropertyName == nameof(st.KeyUiFontSize))
                    TbName.FontSize = st.KeyUiFontSize;
            };
        }

        private void BindInfo()
        {
            if (this.DataContext is KeyInfo keyInfo)
            {
                _keyInfo = keyInfo;

                if (keyInfo.Type == KeyType.Empty)
                    this.Visibility = Visibility.Hidden;
            }
        }

        private void UserControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            BindInfo();
        }

        private void ChangeBackground_Normal()
        {
            Grid_Root.Background = (Brush)FindResource("BrushNormalKey");
        }

        private void ChangeBackground_Activity()
        {
            Grid_Root.Background = (Brush)FindResource("BrushActivityKey");
        }

        public void ShortPressKey()
        {
            if (_keyInfo == null)
                return;

            if (_timerShortPress == null)
            {
                ChangeBackground_Activity();
                foreach (var key in _keyInfo.Keys)
                    KeySimulator.SimulateKeyPress(key);

                _timerShortPress = new(s => Dispatcher.BeginInvoke(() => LongPressKey()), null, LONG_PRESS_DELAY, Timeout.Infinite);
            }
        }

        public void LongPressKey()
        {
            if (_keyInfo == null)
                return;

            if (_timerLongPress == null)
            {
                ChangeBackground_Activity();
                _timerLongPress = new Timer(s =>
                {
                    Dispatcher.BeginInvoke(() =>
                    {
                        foreach (var key in _keyInfo.Keys)
                            KeySimulator.SimulateKeyPress(key);
                    });
                }, null, 0, PRESS_TICK);
            }
        }

        public void ReleaseKey()
        {
            if (_keyInfo == null) return;

            if (_timerShortPress != null || _timerLongPress != null)
            {
                ChangeBackground_Normal();

                _timerShortPress?.Dispose();
                _timerShortPress = null;
                _timerLongPress?.Dispose();
                _timerLongPress = null;

                _isPersistence = false;

                Dispatcher.BeginInvoke(() =>
                {
                    foreach (var key in _keyInfo.Keys.Reverse<KeyCode>())
                    {
                        KeySimulator.SimulateKeyRelease(key);
                        Thread.Sleep(PRESS_TICK);
                    }
                });
            }
        }

        public void EnableHoverMode()
        {
            _hoverModeEnabled = true;
        }

        public void DisableHoverMode()
        {
            _hoverModeEnabled = false;
            ReleaseKey();
        }

        private void Grid_MouseEnter(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed || _hoverModeEnabled)
            {
                LongPressKey();
            }
        }

        private void Grid_MouseLeave(object sender, MouseEventArgs e)
        {
            if (!_isPersistence)
                ReleaseKey();
        }

        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (_hoverModeEnabled)
                return;

            ShortPressKey();
        }

        private void Grid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_hoverModeEnabled)
                return;

            ReleaseKey();
        }

        private void Grid_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (_hoverModeEnabled)
                return;

            if (_isPersistence)
            {
                ReleaseKey();
            }
            else
            {
                _isPersistence = true;
                LongPressKey();
            }
        }
    }
}
