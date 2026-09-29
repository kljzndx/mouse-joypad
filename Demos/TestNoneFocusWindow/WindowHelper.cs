using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Interop;

using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.UI.WindowsAndMessaging;

namespace TestNoneFocusWindow
{
    public static class WindowHelper
    {
        public static void ApplyWindowState(Window wd)
        {
            var wInfo = new WindowInteropHelper(wd);
            HWND handle = new(wInfo.Handle);

            var cLong = PInvoke.GetWindowLong(handle, WINDOW_LONG_PTR_INDEX.GWL_EXSTYLE);
            PInvoke.SetWindowLong(handle, WINDOW_LONG_PTR_INDEX.GWL_EXSTYLE, cLong | (int)WINDOW_EX_STYLE.WS_EX_NOACTIVATE);
        }
    }
}
