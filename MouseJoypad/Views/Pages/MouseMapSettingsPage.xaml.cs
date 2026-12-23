using MouseJoypad.Models;

using SharpHook.Data;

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

namespace MouseJoypad.Views.Pages
{
    /// <summary>
    /// MouseMapSettingsPage.xaml 的交互逻辑
    /// </summary>
    public partial class MouseMapSettingsPage : UserControl
    {
        public MouseMapSettingsPage()
        {
            InitializeComponent();
        }

        private MouseMapInfo GetMapInfo() => (MouseMapInfo)List_MapLayout.SelectedItem;

        private void Check_ReleaseStick_Off_Click(object sender, RoutedEventArgs e)
        {
            GetMapInfo().ReleaseStickKey = null;
        }

        private void Check_ReleaseStick_On_Click(object sender, RoutedEventArgs e)
        {
            GetMapInfo().ReleaseStickKey = SharpHook.Data.MouseButton.Button1;
        }
    }
}
