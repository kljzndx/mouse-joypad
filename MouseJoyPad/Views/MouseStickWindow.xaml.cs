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

using Windows.Win32;

namespace MouseJoyPad.Views
{
    /// <summary>
    /// MouseStickWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MouseStickWindow : Window
    {
        private static readonly Point NULL_POINT = new(-1, -1);

        private GlobalSettings _settings;
        private SimpleGlobalHook _hook;

        private bool _canBeHide;
        private Timer? _hideTimer;
        private Point _mousePos = NULL_POINT;

        private Dictionary<SharpHook.Data.MouseButton, KeyService> _mapCache = new();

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
            _hook.MouseWheel += _hook_MouseWheel;
        }

        private void ApplySize()
        {
            this.Width = _settings.KeyUiWidth * 3;
            this.Height = _settings.KeyUiHeight * 3;
        }

        private void ShowDpad(Point mousePosition)
        {
            _mousePos = mousePosition;

            var source = PresentationSource.FromVisual(this);

            this.Left = (mousePosition.X * source.CompositionTarget.TransformFromDevice.M11) - (_settings.KeyUiWidth * 1.5);
            this.Top = (mousePosition.Y * source.CompositionTarget.TransformFromDevice.M22) - (_settings.KeyUiHeight * 1.5);
            this.Show();

            Dpad_Main.EnableHoverMode();
        }

        private void HideDpad()
        {
            _mousePos = NULL_POINT;
            this.Hide();
            Dpad_Main.DisableHoverMode();
        }

        private void LockPos()
        {
            if (_mousePos == NULL_POINT) return;

            PInvoke.SetCursorPos((int)_mousePos.X, (int)_mousePos.Y);
            PInvoke.ClipCursor(new((int)_mousePos.X-1, (int)_mousePos.Y-1, (int)_mousePos.X+1, (int)_mousePos.Y+1));
        }

        private void UnlockPos()
        {
            PInvoke.ClipCursor(null);
            Dpad_Main.EnableHoverMode();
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
            else if (this.Visibility == Visibility.Visible)
            {
                if (e.Data.Button == _settings.FloatDpadResetPosKey)
                {
                    e.SuppressEvent = true;

                    LockPos();
                }
                else
                {
                    var mapLayout = _settings.MouseMapLayouts[_settings.CurrentMouseMapId];

                    switch (e.Data.Button)
                    {
                        case SharpHook.Data.MouseButton.NoButton:
                            break;
                        case SharpHook.Data.MouseButton.Button1:
                            if (mapLayout.LeftButtonMap != null)
                            {
                                e.SuppressEvent = true;

                                var sv = new KeyService(mapLayout.LeftButtonMap);
                                sv.PressKey();
                                _mapCache[e.Data.Button] = sv;
                            }
                            break;
                        case SharpHook.Data.MouseButton.Button2:
                            if (mapLayout.RightButtonMap != null)
                            {
                                e.SuppressEvent = true;

                                var sv = new KeyService(mapLayout.RightButtonMap);
                                sv.PressKey();
                                _mapCache[e.Data.Button] = sv;
                            }
                            break;
                        case SharpHook.Data.MouseButton.Button3:
                            if (mapLayout.MiddleButtonMap != null)
                            {
                                e.SuppressEvent = true;

                                var sv = new KeyService(mapLayout.MiddleButtonMap);
                                sv.PressKey();
                                _mapCache[e.Data.Button] = sv;
                            }
                            break;
                        case SharpHook.Data.MouseButton.Button4:
                            if (mapLayout.SideDownButtonMap != null)
                            {
                                e.SuppressEvent = true;

                                var sv = new KeyService(mapLayout.SideDownButtonMap);
                                sv.PressKey();
                                _mapCache[e.Data.Button] = sv;
                            }
                            break;
                        case SharpHook.Data.MouseButton.Button5:
                            if (mapLayout.SideUpButtonMap != null)
                            {
                                e.SuppressEvent = true;

                                var sv = new KeyService(mapLayout.SideUpButtonMap);
                                sv.PressKey();
                                _mapCache[e.Data.Button] = sv;
                            }
                            break;
                        default:
                            break;
                    }
                }

            }
        }

        private void _hook_MouseReleased(object? sender, MouseHookEventArgs e)
        {
            if (e.Data.Button == _settings.FloatDpadWakeKey)
            {
                e.SuppressEvent = true;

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
                        _settings.Save();
                    }
                });
            }
            else if (this.Visibility == Visibility.Visible)
            {
                if (e.Data.Button == _settings.FloatDpadResetPosKey)
                {
                    e.SuppressEvent = true;

                    this.Dispatcher.BeginInvoke(UnlockPos);
                }

                if (_mapCache.ContainsKey(e.Data.Button))
                {
                    e.SuppressEvent = true;

                    _mapCache[e.Data.Button].ReleaseKey();
                    _mapCache.Remove(e.Data.Button);
                }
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
