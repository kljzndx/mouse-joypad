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
    public partial class KeyboardLayoutSettingsPage : UserControl
    {
        public KeyboardLayoutSettingsPage()
        {
            InitializeComponent();
        }

        private void Input_KeyUi_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                var sd = (TextBox)sender;
                sd.GetBindingExpression(TextBox.TextProperty).UpdateSource();
            }
        }

        private void Btn_AddLayout_Click(object sender, RoutedEventArgs e)
        {
            (List_Layouts.ItemsSource as IList<LayoutInfo>)?.Add(new("新布局", [KeysContainer.CreateEmpty()]));
        }

        private void Btn_RemoveLayout_Click(object sender, RoutedEventArgs e)
        {
            var list = List_Layouts.ItemsSource as IList<LayoutInfo>;
            if (list == null || list.Count < 2 || List_Layouts.SelectedIndex == -1)
                return;

            list.RemoveAt(List_Layouts.SelectedIndex);
        }

        private void Btn_AddColumn_Click(object sender, RoutedEventArgs e)
        {
            (List_Columns.ItemsSource as IList<KeysContainer>)?.Add(KeysContainer.CreateEmpty());
        }

        private void Btn_RemoveColumn_Click(object sender, RoutedEventArgs e)
        {
            var list = List_Columns.ItemsSource as IList<KeysContainer>;
            if (list == null || list.Count < 2 || List_Columns.SelectedIndex == -1)
                return;

            list.RemoveAt(List_Columns.SelectedIndex);
        }

        private void Btn_AddKeys_Click(object sender, RoutedEventArgs e)
        {
            (List_Keys.ItemsSource as IList<KeyInfo>)?.Add(KeyInfo.CreateEmpty());
        }

        private void Btn_RemoveKeys_Click(object sender, RoutedEventArgs e)
        {
            var list = List_Keys.ItemsSource as IList<KeyInfo>;
            if (list == null || list.Count < 2 || List_Keys.SelectedIndex == -1)
                return;

            list.RemoveAt(List_Keys.SelectedIndex);
        }

        private void Input_KeyName_TextChanged(object sender, TextChangedEventArgs e)
        {
            ((KeysContainer)List_Columns.SelectedItem).NotifyUi_Items();
        }

        private void Check_ContainerList_Click(object sender, RoutedEventArgs e)
        {
            ((KeysContainer)List_Columns.SelectedItem).ChangeType(ContainerType.List);
        }

        private void Check_ContainerDpad_Click(object sender, RoutedEventArgs e)
        {
            ((KeysContainer)List_Columns.SelectedItem).ChangeType(ContainerType.Dpad);
        }

        private void Check_KeyEmpty_Click(object sender, RoutedEventArgs e)
        {
            ((KeyInfo)List_Keys.SelectedItem).ChangeType(KeyType.Empty);
        }

        private void Check_KeySingle_Click(object sender, RoutedEventArgs e)
        {
            ((KeyInfo)List_Keys.SelectedItem).ChangeType(KeyType.Single);
        }

        private void Btn_Save_Click(object sender, RoutedEventArgs e)
        {
            var settings = (GlobalSettings)DataContext;
            settings.NotifyUi_KeyboardLayouts();
            settings.Save();
        }
    }
}
