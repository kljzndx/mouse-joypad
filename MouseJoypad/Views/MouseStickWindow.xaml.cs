using CommunityToolkit.Mvvm.DependencyInjection;

using MouseJoypad.Helpers;
using MouseJoypad.Models;
using MouseJoypad.Services;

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

using Windows.Win32;

namespace MouseJoypad.Views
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

        private MouseMapInfo _lastMapInfo;
        private bool _isMapInfoChanged;
        private MouseMapInfo GetMapLayout() => _settings.MouseMapLayouts[_settings.CurrentMouseMapId];
        private Dictionary<SharpHook.Data.MouseButton, KeyService> _mapCache = new();
        private Dictionary<SharpHook.Data.MouseButton, Func<KeyInfo?>> _mapGetters;

        public MouseStickWindow()
        {
            _settings = Ioc.Default.GetRequiredService<GlobalSettings>();
            _settings.PropertyChanged += Settings_PropertyChanged;

            _mapGetters = new();
            _mapGetters[SharpHook.Data.MouseButton.Button1] = () => GetMapLayout().LeftButtonMap;
            _mapGetters[SharpHook.Data.MouseButton.Button2] = () => GetMapLayout().RightButtonMap;
            _mapGetters[SharpHook.Data.MouseButton.Button3] = () => GetMapLayout().MiddleButtonMap;
            _mapGetters[SharpHook.Data.MouseButton.Button4] = () => GetMapLayout().SideDownButtonMap;
            _mapGetters[SharpHook.Data.MouseButton.Button5] = () => GetMapLayout().SideUpButtonMap;

            InitializeComponent();

            Dpad_Main.DataContext = _settings.FloatDpadLayout;
            Panel_MapInfo.DataContext = GetMapLayout();
            _lastMapInfo = GetMapLayout();

            _hook = Ioc.Default.GetRequiredService<SimpleGlobalHook>();
            _hook.MousePressed += _hook_MousePressed;
            _hook.MouseReleased += _hook_MouseReleased;
            _hook.MouseWheel += _hook_MouseWheel;
        }

        private void ShowDpad(Point mousePosition)
        {
            var source = PresentationSource.FromVisual(this);

            this.Left = (mousePosition.X * source.CompositionTarget.TransformFromDevice.M11) - (_settings.KeyUiWidth * 1.5);
            this.Top = (mousePosition.Y * source.CompositionTarget.TransformFromDevice.M22) - (_settings.KeyUiHeight * 1.5);
            this.Show();

            Dpad_Main.EnableHoverMode();
			Box_Disable.Visibility = ShowOrHide(GetMapLayout().IsStickModeAlwaysOff);
        }

        private void HideDpad()
        {
            this.Hide();
            Dpad_Main.DisableHoverMode();
        }

        private void Settings_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_settings.CurrentMouseMapId) && GetMapLayout() != _lastMapInfo)
            {
                _lastMapInfo = GetMapLayout();
                _isMapInfoChanged = true;
                Panel_MapInfo.DataContext = GetMapLayout();
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            WindowHelper.ApplyNoFocusStyle(this);
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            _hook.MousePressed -= _hook_MousePressed;
            _hook.MouseReleased -= _hook_MouseReleased;
            _hook.MouseWheel -= _hook_MouseWheel;
			
            Dpad_Main.DisableHoverMode();
        }

        private Visibility ShowOrHide(bool arg) => arg ? Visibility.Visible : Visibility.Collapsed;

        private void _hook_MousePressed(object? sender, MouseHookEventArgs e)
        {
            if (_settings.DisableAllService)
                return;

            if (e.Data.Button == _settings.FloatDpadWakeKey && e.Data.Button != SharpHook.Data.MouseButton.Button1)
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
                        _hideTimer = new((s) => this.Dispatcher.BeginInvoke(() => _canBeHide = true), null, _settings.KeyLongPressDelay, Timeout.Infinite);
                    }
                });
            }
            
            if (this.Visibility == Visibility.Visible)
            {
                e.SuppressEvent = true;

                var mapLayout = GetMapLayout();
                if (e.Data.Button == mapLayout.ReleaseStickKey)
                {
                    this.Dispatcher.BeginInvoke(() => Box_Disable.Visibility = ShowOrHide(!mapLayout.IsStickModeAlwaysOff));
                }
                else
                {
                    var info = _mapGetters[e.Data.Button]();
                    if (info != null)
                    {
                        var sv = new KeyService(info);
                        sv.PressKey();
                        _mapCache[e.Data.Button] = sv;
                    }
                }
            }
        }

        private void _hook_MouseReleased(object? sender, MouseHookEventArgs e)
        {
            if (this.Visibility != Visibility.Visible)
                return;

            e.SuppressEvent = true;

            if (e.Data.Button == _settings.FloatDpadWakeKey)
            {
                foreach (var item in _mapCache)
                {
                    item.Value.ReleaseKey();
                }
                _mapCache.Clear();

                this.Dispatcher.BeginInvoke(() =>
                {
                    if (this.Visibility == Visibility.Visible && _canBeHide)
                    {
                        HideDpad();
                        _canBeHide = false;

                        if (_isMapInfoChanged)
                            _settings.Save();
                        _isMapInfoChanged = false;
                    }
                });
            }

            var mapLayout = GetMapLayout();
            if (e.Data.Button == mapLayout.ReleaseStickKey)
            {
                this.Dispatcher.BeginInvoke(() => Box_Disable.Visibility = ShowOrHide(mapLayout.IsStickModeAlwaysOff));
            }

            if (_mapCache.ContainsKey(e.Data.Button))
            {
                _mapCache[e.Data.Button].ReleaseKey();
                _mapCache.Remove(e.Data.Button);
            }
        }

        private void _hook_MouseWheel(object? sender, MouseWheelHookEventArgs e)
        {
            if (this.Visibility == Visibility.Visible)
            {
                e.SuppressEvent = true;

                if (e.Data.Rotation < 0)  // 滚轮向下，ID增加
                {
                    _settings.CurrentMouseMapId += 1;
                }
                else
                {
                    _settings.CurrentMouseMapId -= 1;
                }
            }
        }
    }
}
