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

namespace MouseJoypad.Views.Pages
{
    /// <summary>
    /// LayoutSettingsPage.xaml 的交互逻辑
    /// </summary>
    public partial class LayoutSettingsPage : UserControl
    {
        public LayoutSettingsPage()
        {
            InitializeComponent();
        }

        private void Input_KeyName_TextChanged(object sender, TextChangedEventArgs e)
        {
            ((KeysContainer)List_Columns.SelectedItem).Update_ItemsStr();
        }
    }
}
