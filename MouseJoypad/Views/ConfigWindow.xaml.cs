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
using System.Windows.Shapes;

namespace MouseJoypad.Views
{
    /// <summary>
    /// ConfigWindow.xaml 的交互逻辑
    /// </summary>
    public partial class ConfigWindow : Window
    {
        public ConfigWindow(GlobalSettings settings)
        {
            DataContext = settings;
            InitializeComponent();

            string[] mainMenu = ["游戏键盘", "鼠标映射"];
            List_MainMenu.ItemsSource = mainMenu;
            List_MainMenu.SelectedIndex = 0;

            Loaded += (s, e) => settings.DisableAllService = true;
            Closed += (s, e) => settings.DisableAllService = false;
        }

        private void List_MainMenu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            for (int i = 0; i < Grid_Pages.Children.Count; i++)
            {
                Grid_Pages.Children[i].Visibility = List_MainMenu.SelectedIndex == i ? Visibility.Visible : Visibility.Collapsed;
            }
        }
    }
}
