using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;

using Windows.Win32;

namespace MouseJoyPad.Helpers
{
    public class MouseLockHelper
    {
        private const int GAP = 30;

        public static MouseLockHelper CreateBind(UIElement container, FrameworkElement movableArea)
        {
            return new MouseLockHelper(container, movableArea);
        }

        private UIElement _container;
        private FrameworkElement _movableArea;

        private System.Drawing.Point _mouseLockPos;

        private MouseLockHelper(UIElement container, FrameworkElement movableArea)
        {
            _container = container;
            _movableArea = movableArea;

            _container.MouseDown += Container_MouseDown;
            _container.MouseMove += Container_MouseMove;
        }

        ~MouseLockHelper()
        {
            RemoveBind();
        }

        public void RemoveBind()
        {
            _container.MouseDown -= Container_MouseDown;
            _container.MouseMove -= Container_MouseMove;
        }

        private bool CheckRange(double val, double max)
        {
            return val > GAP && val < max - GAP;
        }

        // 两个轴向分别锁定，并且在按下左键时判断是否在边界内，如果不在边界内则直接全向锁定。
        private bool _isLockedX;
        private bool _isLockedY;
        private bool _isInRectAtMouseDown;

        private void Container_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var pos = e.GetPosition(_movableArea);
            int mouseX = (int)pos.X;
            int mouseY = (int)pos.Y;

            bool isOwnerX = CheckRange(mouseX, _movableArea.ActualWidth);
            bool isOwnerY = CheckRange(mouseY, _movableArea.ActualHeight);

            _isInRectAtMouseDown = isOwnerX && isOwnerY;
        }

        private void Container_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Released)
            {
                _isLockedX = false;
                _isLockedY = false;
            }

            if (e.LeftButton == MouseButtonState.Pressed)
            {
                var pos = e.GetPosition(_movableArea);
                int mouseX = (int)pos.X;
                int mouseY = (int)pos.Y;

                bool isOverX = !CheckRange(mouseX, _movableArea.ActualWidth);
                bool isOverY = !CheckRange(mouseY, _movableArea.ActualHeight);

                if (!isOverX && !isOverY)
                {
                    _isLockedX = false;
                    _isLockedY = false;
                }

                if (isOverX || isOverY)
                {
                    PInvoke.GetCursorPos(out var realPos);

                    if (!_isInRectAtMouseDown && (!_isLockedX || !_isLockedY))
                    {
                        _isLockedX = true;
                        _mouseLockPos.X = realPos.X;

                        _isLockedY = true;
                        _mouseLockPos.Y = realPos.Y;
                    }
                    if (isOverX && !_isLockedX)
                    {
                        _isLockedX = true;
                        _mouseLockPos.X = realPos.X;
                    }
                    if (isOverY && !_isLockedY)
                    {
                        _isLockedY = true;
                        _mouseLockPos.Y = realPos.Y;
                    }

                    if (_isInRectAtMouseDown)
                    {
                        if (!isOverX && _isLockedX)
                        {
                            _isLockedX = false;
                        }

                        if (!isOverY && _isLockedY)
                        {
                            _isLockedY = false;
                        }
                    }

                    if (!_isLockedX)
                        _mouseLockPos.X = realPos.X;

                    if (!_isLockedY)
                        _mouseLockPos.Y = realPos.Y;

                    PInvoke.SetCursorPos(_mouseLockPos.X, _mouseLockPos.Y);
                }
            }
        }
    }
}
