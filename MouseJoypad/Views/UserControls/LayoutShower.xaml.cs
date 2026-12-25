using CommunityToolkit.Mvvm.DependencyInjection;

using MouseJoypad.Models;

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

    public class LayoutBuildedEventArgs : EventArgs
    {
        public LayoutBuildedEventArgs(Size layoutSize)
        {
            LayoutSize = layoutSize;
        }

        public Size LayoutSize { get; set; }
    }

    /// <summary>
    /// LayoutShower.xaml 的交互逻辑
    /// </summary>
    public partial class LayoutShower : UserControl
    {
        private GlobalSettings _settings;
        private LayoutInfo? _lastInfo;

        public LayoutShower()
        {
            _settings = Ioc.Default.GetRequiredService<GlobalSettings>();
            _settings.PropertyChanged += Settings_PropertyChanged;

            InitializeComponent();
        }

        public event EventHandler<LayoutBuildedEventArgs>? LayoutBuilded;

        private Size ResizeLayout(LayoutInfo info)
        {
            Size sz = new(0, 0);

            var keyWidth = _settings.KeyUiWidth;
            var keyHeight = _settings.KeyUiHeight;

            foreach (var item in info.Items)
            {
                switch (item.Type)
                {
                    case ContainerType.List:
                        sz.Width += keyWidth;
                        sz.Height = Math.Max(sz.Height, keyHeight * item.Items.Count);
                        break;
                    case ContainerType.Dpad:
                        sz.Width += keyWidth * 3;
                        sz.Height = Math.Max(sz.Height, keyHeight * 3);
                        break;
                    default:
                        throw new NotImplementedException("未知的 KeyInfo 类型");
                }
            }

            LayoutBuilded?.Invoke(this, new(sz));
            return sz;
        }

        public Size BuildLayout(LayoutInfo info)
        {
            _lastInfo = info;
            Box_Root.Children.Clear();

            foreach (var item in info.Items)
            {
                var stackBox = new StackPanel() { Orientation = Orientation.Vertical };

                if (item.Type == ContainerType.Dpad)
                    stackBox.VerticalAlignment = VerticalAlignment.Center;

                foreach (var key in item.Items)
                {
                    switch (key.Type)
                    {
                        case KeyType.Empty:
                        case KeyType.Single:
                            var keyUi = new KeyButton() { DataContext = key };
                            stackBox.Children.Add(keyUi);
                            break;
                        case KeyType.Dpad:
                            var dpadUi = new DpadZone() { DataContext = key };
                            stackBox.Children.Add(dpadUi);
                            break;
                        default:
                            throw new NotImplementedException("未知的 KeyInfo 类型");
                    }
                }

                Box_Root.Children.Add(stackBox);
            }

            return ResizeLayout(info);
        }

        private void Settings_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (_lastInfo == null)
                return;

            string prop = e.PropertyName ?? "";

            if (prop.Contains("KeyUi"))
                ResizeLayout(_lastInfo);

            if (prop == nameof(_settings.KeyboardLayouts))
                BuildLayout(_lastInfo);
        }

        private void UserControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is int id)
                BuildLayout(_settings.KeyboardLayouts[id]);
            if (e.NewValue is LayoutInfo ly)
                BuildLayout(ly);
        }
    }
}
