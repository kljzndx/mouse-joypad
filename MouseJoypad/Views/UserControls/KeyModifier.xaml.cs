using CommunityToolkit.Mvvm.DependencyInjection;

using MouseJoypad.Helpers;
using MouseJoypad.Models;

using SharpHook;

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

namespace MouseJoypad.Views.UserControls
{
    /// <summary>
    /// KeyRecorder.xaml 的交互逻辑
    /// </summary>
    public partial class KeyModifier : UserControl
    {
        public static readonly DependencyProperty ModifyIndexProperty = DependencyProperty.Register(nameof(ModifyIndex), typeof(int), typeof(KeyModifier), new PropertyMetadata(-1, OnModifyIndexChanged));

        private KeyInfo? _info;

        public KeyModifier()
        {
            InitializeComponent();

            DataContextChanged += UserControl_DataContextChanged;
        }

        public int ModifyIndex
        {
            get { return (int)GetValue(ModifyIndexProperty); }
            set { SetValue(ModifyIndexProperty, value); }
        }

        private bool CheckIndex()
        {
            return _info != null &&
                   ModifyIndex >= 0 &&
                   ModifyIndex < _info.Keys.Count;
        }

        private void ShowKey()
        {
            if (_info == null || !CheckIndex())
                return;

            Text_Key.Text = _info.Keys[ModifyIndex].ToNameString();
        }

        private void Modify(KeyCode key)
        {
            StopRec();

            if (_info == null || !CheckIndex())
                return;

            _info.Keys[ModifyIndex] = key;
            _info.NotifyUi_Keys();
        }

        private void StartRec()
        {
            var hook = Ioc.Default.GetRequiredService<SimpleGlobalHook>();
            hook.KeyPressed += Hook_KeyPressed;
            hook.KeyReleased += Hook_KeyReleased;

            Box_Text.Background = (Brush)FindResource("RecBrush");
            Btn_Cancel.Visibility = Visibility.Visible;
        }

        private void StopRec()
        {
            var hook = Ioc.Default.GetRequiredService<SimpleGlobalHook>();
            hook.KeyPressed -= Hook_KeyPressed;
            hook.KeyReleased -= Hook_KeyReleased;

            Box_Text.Background = (Brush)FindResource("UnRecBrush");
            Btn_Cancel.Visibility = Visibility.Collapsed;
        }

        private static void OnModifyIndexChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((KeyModifier)d).ShowKey();
        }

        private void UserControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is not KeyInfo key)
                return;

            if (_info != null)
                _info.PropertyChanged -= OnInfoPropertyChanged;

            _info = key;
            _info.PropertyChanged += OnInfoPropertyChanged;

            ShowKey();
        }

        private void OnInfoPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_info.Keys))
                ShowKey();
        }

        private void Hook_KeyPressed(object? sender, KeyboardHookEventArgs e)
        {
            e.SuppressEvent = true;
        }

        private void Hook_KeyReleased(object? sender, KeyboardHookEventArgs e)
        {
            e.SuppressEvent = true;
            this.Dispatcher.BeginInvoke(() => Modify(e.Data.KeyCode));
        }

        private void Btn_Modify_Click(object sender, RoutedEventArgs e)
        {
            StartRec();
        }

        private void Btn_Cancel_Click(object sender, RoutedEventArgs e)
        {
            StopRec();
        }
    }
}
