using CommunityToolkit.Mvvm.DependencyInjection;

using MouseJoypad.Models;
using MouseJoypad.Services;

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

namespace MouseJoypad.Views.UserControls
{
    /// <summary>
    /// KeyButton.xaml 的交互逻辑
    /// </summary>
    public partial class KeyButton : UserControl
    {
        private KeyService? _keyServices;

        private bool _isPersistence;
        private bool _hoverModeEnabled;

        public KeyButton()
        {
            InitializeComponent();
            BindStyle();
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
                _keyServices = new(keyInfo);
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

        private void PressKey()
        {
            ChangeBackground_Activity();
            _keyServices?.PressKey();
        }

        private void ReleaseKey()
        {
            _keyServices?.ReleaseKey();
            ChangeBackground_Normal();
            _isPersistence = false;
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
                PressKey();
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

            PressKey();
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
                PressKey();
            }
        }
    }
}
