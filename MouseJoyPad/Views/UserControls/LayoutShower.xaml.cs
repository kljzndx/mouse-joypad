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

namespace MouseJoyPad.Views.UserControls
{
    /// <summary>
    /// LayoutShower.xaml 的交互逻辑
    /// </summary>
    public partial class LayoutShower : UserControl
    {
        public LayoutShower()
        {
            InitializeComponent();
        }

        public void BuildLayout(LayoutInfo info)
        {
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
        }
    }
}
