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
        private const int GAP = 10;

        public static MouseLockHelper CreateBind(UIElement container, FrameworkElement movableArea)
        {
            return new MouseLockHelper(container, movableArea);
        }

        private UIElement _container;
        private FrameworkElement _movableArea;

        private MouseLockHelper(UIElement container, FrameworkElement movableArea)
        {
            _container = container;
            _movableArea = movableArea;

            _container.MouseDown += Container_MouseDown;
            _container.MouseUp += Container_MouseUp;
        }

        ~MouseLockHelper()
        {
            RemoveBind();
        }

        public void RemoveBind()
        {
            _container.MouseDown -= Container_MouseDown;
            _container.MouseUp -= Container_MouseUp;
        }

        private void Container_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var lt = _movableArea.PointToScreen(new(GAP, GAP));
            var rb = _movableArea.PointToScreen(new(_movableArea.ActualWidth - GAP, _movableArea.ActualHeight - GAP));

            PInvoke.ClipCursor(new((int)lt.X, (int)lt.Y, (int)rb.X, (int)rb.Y));
        }

        private void Container_MouseUp(object sender, MouseButtonEventArgs e)
        {
            PInvoke.ClipCursor(null);
        }
    }
}
