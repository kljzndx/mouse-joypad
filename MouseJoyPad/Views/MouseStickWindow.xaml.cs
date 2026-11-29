using CommunityToolkit.Mvvm.DependencyInjection;

using MouseJoyPad.Helpers;
using MouseJoyPad.Models;

using SharpHook;
using SharpHook.Data;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MouseJoyPad.Views
{
    /// <summary>
    /// MouseStickWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MouseStickWindow : Window
    {
        private GlobalSettings _settings;
        private SimpleGlobalHook _hook;
        private bool _isPined;

        public MouseStickWindow()
        {
            _settings = Ioc.Default.GetRequiredService<GlobalSettings>();
            _settings.PropertyChanged += Settings_PropertyChanged;
            ApplySize();

            InitializeComponent();

            Dpad_Main.DataContext = _settings.FloatDpadLayout;

            _hook = new();
            _hook.MousePressed += _hook_MousePressed;
            _hook.MouseReleased += _hook_MouseReleased;
        }

        private void ApplySize()
        {
            this.Width = _settings.KeyUiWidth * 3;
            this.Height = _settings.KeyUiHeight * 3;
        }

        private void Settings_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_settings.KeyUiWidth) || e.PropertyName == nameof(_settings.KeyUiHeight))
                ApplySize();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            WindowHelper.ApplyNoFocusStyle(this);
            _hook.RunAsync();
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            _hook.Stop();
            Dpad_Main.DisableHoverMode();
        }

        private void _hook_MousePressed(object? sender, MouseHookEventArgs e)
        {
            if (e.Data.Button == _settings.FloatDpadWakeKey)
            {
                e.SuppressEvent = true;

                this.Dispatcher.BeginInvoke(() =>
                {
                    var source = PresentationSource.FromVisual(this);

                    this.Left = (e.Data.X * source.CompositionTarget.TransformFromDevice.M11) - (this.Width / 2);
                    this.Top = (e.Data.Y * source.CompositionTarget.TransformFromDevice.M22) - (this.Height / 2);
                    this.Show();

                    Dpad_Main.EnableHoverMode();
                });
            }
        }

        private void _hook_MouseReleased(object? sender, MouseHookEventArgs e)
        {
            if (e.Data.Button == _settings.FloatDpadWakeKey)
            {
                e.SuppressEvent = true;

                this.Dispatcher.BeginInvoke(() =>
                {
                    if (!this._isPined)
                        this.Hide();

                    Dpad_Main.DisableHoverMode();
                    this._isPined = false;
                });
            }
        }

        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.RightButton == MouseButtonState.Pressed)
            {
                _isPined = true;
            }
        }
    }
}
