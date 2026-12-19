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
    /// KeysRecorder.xaml 的交互逻辑
    /// </summary>
    public partial class KeyListRecorder : UserControl
    {
        private enum OperationType
        {
            Add,
            Modify
        }

        private OperationType _operation;
        private KeyInfo? _info;

        public KeyListRecorder()
        {
            InitializeComponent();
        }

        public event EventHandler? KeyListChanged;

        private void StartRec()
        {
            var hook = Ioc.Default.GetRequiredService<SimpleGlobalHook>();
            hook.KeyPressed += Hook_KeyPressed;
            hook.KeyReleased += Hook_KeyReleased;

            Box_Text.Background = (Brush)FindResource("RecBrush");
            DisableCover.Visibility = Visibility.Visible;
        }

        private void StopRec()
        {
            var hook = Ioc.Default.GetRequiredService<SimpleGlobalHook>();
            hook.KeyPressed -= Hook_KeyPressed;
            hook.KeyReleased -= Hook_KeyReleased;

            Box_Text.Background = (Brush)FindResource("UnRecBrush");
            DisableCover.Visibility = Visibility.Collapsed;
        }

        private void AddOrModify(KeyCode key)
        {
            StopRec();

            if (_info == null)
                return;

            switch (_operation)
            {
                case OperationType.Add:
                    _info.Keys.Add(key);
                    break;
                case OperationType.Modify:
                    RemoveLast();
                    _info.Keys.Add(key);
                    break;
                default:
                    throw new NotImplementedException("未知的【键位录制】操作类型");
            }

            _info.Name = _info.Keys.ToAllNameString(true);
            KeyListChanged?.Invoke(this, EventArgs.Empty);
        }

        private void RemoveLast()
        {
            if (_info == null || _info.Keys.Count < 2)
                return;

            _info.Keys.Remove(_info.Keys.Last());
            _info.Name = _info.Keys.ToAllNameString(true);

            KeyListChanged?.Invoke(this, EventArgs.Empty);
        }

        private void UserControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            _info = e.NewValue as KeyInfo;
        }

        private void Hook_KeyPressed(object? sender, KeyboardHookEventArgs e)
        {
            e.SuppressEvent = true;
        }

        private void Hook_KeyReleased(object? sender, KeyboardHookEventArgs e)
        {
            e.SuppressEvent = true;
            this.Dispatcher.BeginInvoke(() => AddOrModify(e.Data.KeyCode));
        }

        private void Btn_Modify_Click(object sender, RoutedEventArgs e)
        {
            _operation = OperationType.Modify;
            StartRec();
        }

        private void Btn_Add_Click(object sender, RoutedEventArgs e)
        {
            _operation = OperationType.Add;
            StartRec();
        }

        private void Btn_Remove_Click(object sender, RoutedEventArgs e)
        {
            RemoveLast();
        }

        private void DisableCover_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            StopRec();
        }

        private void DisableCover_TouchUp(object sender, TouchEventArgs e)
        {
            StopRec();
        }
    }
}
