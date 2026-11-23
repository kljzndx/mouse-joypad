using MouseJoyPad.Helpers;
using MouseJoyPad.Models;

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

using Windows.Win32;

namespace MouseJoyPad.Views.UserControls
{
    /// <summary>
    /// DpadZone.xaml 的交互逻辑
    /// </summary>
    public partial class DpadZone : UserControl
    {
        private bool _forceLock;
        private bool _hoverMode;

        public DpadZone()
        {
            InitializeComponent();

            BuildLayout();
        }

        private void BuildLayout()
        {
            if (DataContext is not KeyInfo info ||
                info.Type != KeyType.Dpad ||
                info.Keys.Count < 4)
                return;

            // keys 数组包含“上、下、左、右”四个键
            var arrowKeys = new List<KeyInfo>()
            {
                new(KeyType.Single, "", [info.Keys[0], info.Keys[2]]),
                new(KeyType.Single, info.Keys[0].ToNameString(), [info.Keys[0]]),
                new(KeyType.Single, "", [info.Keys[0], info.Keys[3]]),

                new(KeyType.Single, info.Keys[2].ToNameString(), [info.Keys[2]]),
                new(KeyType.Single, info.Keys[3].ToNameString(), [info.Keys[3]]),

                new(KeyType.Single, "", [info.Keys[1], info.Keys[2]]),
                new(KeyType.Single, info.Keys[1].ToNameString(), [info.Keys[1]]),
                new(KeyType.Single, "", [info.Keys[1], info.Keys[3]]),
            };

            for (int i = 0; i < arrowKeys.Count; i++)
                ((KeyButton)Grid_Root.Children[i]).DataContext = arrowKeys[i];
        }

        private void UserControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            BuildLayout();
        }

        private void LockMousePos()
        {
            var gap = 10;
            var lt = Grid_Root.PointToScreen(new(gap, gap));
            var rb = Grid_Root.PointToScreen(new(Grid_Root.ActualWidth - gap, Grid_Root.ActualHeight - gap));

            PInvoke.ClipCursor(new((int)lt.X, (int)lt.Y, (int)rb.X, (int)rb.Y));
        }

        private void UnlockMousePos()
        {
            PInvoke.ClipCursor(null);
        }

        public void EnableHoverMode()
        {
            _hoverMode = true;
            LockMousePos();

            foreach (var item in Grid_Root.Children)
                if (item is KeyButton btn)
                    btn.EnableHoverMode();
        }

        public void DisableHoverMode()
        {
            _hoverMode = false;
            UnlockMousePos();

            foreach (var item in Grid_Root.Children)
                if (item is KeyButton btn)
                    btn.DisableHoverMode();
        }

        private void Grid_Root_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!_forceLock && !_hoverMode)
                LockMousePos();
        }

        private void Grid_Root_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!_forceLock && !_hoverMode)
                UnlockMousePos();
        }

        private void Border_Cross_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (_hoverMode)
                return;

            if (_forceLock)
            {
                _forceLock = false;
                UnlockMousePos();
                Border_Cross.Background = (Brush)FindResource("BrushNormalKey");
            }
            else
            {
                _forceLock = true;
                LockMousePos();
                Border_Cross.Background = (Brush)FindResource("BrushActivityKey");
            }
        }
    }
}
