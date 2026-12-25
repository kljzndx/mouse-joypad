using MouseJoypad.Models;

using SharpHook.Data;

using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    public static class MouseMapPropNames
    {
        public static string Left = nameof(MouseMapInfo.LeftButtonMap);
        public static string Right = nameof(MouseMapInfo.RightButtonMap);
        public static string Middle = nameof(MouseMapInfo.MiddleButtonMap);
        public static string SideDown = nameof(MouseMapInfo.SideDownButtonMap);
        public static string SideUp = nameof(MouseMapInfo.SideUpButtonMap);
    }

    /// <summary>
    /// MouseMapSettingsPage.xaml 的交互逻辑
    /// </summary>
    public partial class MouseMapSettingsPage : UserControl
    {
        public MouseMapSettingsPage()
        {
            InitializeComponent();

            List<SharpHook.Data.MouseButton> list =
            [
                SharpHook.Data.MouseButton.Button3,
                SharpHook.Data.MouseButton.Button2,
                SharpHook.Data.MouseButton.Button5,
                SharpHook.Data.MouseButton.Button4,
            ];

            DropDown_OpenStickKey.ItemsSource = list;
        }

        private MouseMapInfo GetMapInfo() => (MouseMapInfo)List_MapLayout.SelectedItem;

        private void Btn_AddMapLayout_Click(object sender, RoutedEventArgs e)
        {
            (List_MapLayout.ItemsSource as IList<MouseMapInfo>)?.Add(new() { Name = "新映射配置" });
        }

        private void Btn_RemoveMapLayout_Click(object sender, RoutedEventArgs e)
        {
            var list = List_MapLayout.ItemsSource as IList<MouseMapInfo>;
            if (list == null || list.Count < 2 || List_MapLayout.SelectedIndex == -1)
                return;

            list.RemoveAt(List_MapLayout.SelectedIndex);
        }

        private void Check_ReleaseStick_Off_Click(object sender, RoutedEventArgs e)
        {
            GetMapInfo().ReleaseStickKey = null;
        }

        private void Check_ReleaseStick_On_Click(object sender, RoutedEventArgs e)
        {
            GetMapInfo().ReleaseStickKey = SharpHook.Data.MouseButton.Button1;
        }

        private void Check_MouseMap_Off_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not RadioButton rb || rb.Tag is not string propName)
                return;

            typeof(MouseMapInfo).GetProperty(propName)?.SetValue(GetMapInfo(), null);
        }

        private void Check_MouseMap_On_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not RadioButton rb || rb.Tag is not string propName)
                return;

            typeof(MouseMapInfo).GetProperty(propName)?.SetValue(GetMapInfo(), KeyInfo.CreateSingle());
        }

        private void Btn_SaveSettings_Click(object sender, RoutedEventArgs e)
        {
            ((GlobalSettings)DataContext).Save();
        }
    }
}
