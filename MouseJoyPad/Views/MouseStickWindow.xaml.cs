using CommunityToolkit.Mvvm.DependencyInjection;

using MouseJoyPad.Helpers;
using MouseJoyPad.Models;
using MouseJoyPad.Services;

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

        private bool _canBeHide;
        private Timer? _hideTimer;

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

        private void ShowDpad(Point mousePosition)
        {
            var source = PresentationSource.FromVisual(this);

            this.Left = (mousePosition.X * source.CompositionTarget.TransformFromDevice.M11) - (_settings.KeyUiWidth * 1.5);
            this.Top = (mousePosition.Y * source.CompositionTarget.TransformFromDevice.M22) - (_settings.KeyUiHeight * 1.5);
            this.Show();

            Dpad_Main.EnableHoverMode();
        }

        private void HideDpad()
        {
            this.Hide();
            Dpad_Main.DisableHoverMode();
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
                    if (this.Visibility == Visibility.Visible)
                        _canBeHide = true;
                    else
                    {
						_canBeHide = false;
						_hideTimer?.Dispose();

                        ShowDpad(new(e.Data.X, e.Data.Y));
                        _hideTimer = new((s) => this.Dispatcher.BeginInvoke(() => _canBeHide = true), null, KeyService.LONG_PRESS_DELAY, Timeout.Infinite);
                    }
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
                    if (this.Visibility == Visibility.Visible && _canBeHide)
                    {
                        HideDpad();
                        _canBeHide = false;
                    }
                });
            }
        }
    }
}
