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

using Windows.Win32;

namespace TestLockMousePos
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const int GAP = 10;

        private System.Drawing.Point _mouseLockPos;

        public MainWindow()
        {
            InitializeComponent();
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
            var pos = e.GetPosition(MainBorder);
            int mouseX = (int)pos.X;
            int mouseY = (int)pos.Y;

            bool isOwnerX = CheckRange(mouseX, MainBorder.Width);
            bool isOwnerY = CheckRange(mouseY, MainBorder.Height);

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
                var pos = e.GetPosition(MainBorder);
                int mouseX = (int)pos.X;
                int mouseY = (int)pos.Y;

                bool isOverX = !CheckRange(mouseX, MainBorder.Width);
                bool isOverY = !CheckRange(mouseY, MainBorder.Height);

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
        #region 废案

        // 任意一轴超出范围直接同时锁定鼠标的两个轴向
        //private bool _needLockMouse;
        //private void Container_MouseMove(object sender, MouseEventArgs e)
        //{
        //    if (e.LeftButton == MouseButtonState.Released)
        //        _needLockMouse = true;

        //    if (e.LeftButton == MouseButtonState.Pressed)
        //    {
        //        var pos = e.GetPosition(MainBorder);
        //        int mouseX = (int)pos.X;
        //        int mouseY = (int)pos.Y;

        //        bool isOverX = !CheckRange(mouseX, MainBorder.Width);
        //        bool isOverY = !CheckRange(mouseY, MainBorder.Height);

        //        if (!isOverX && !isOverY)
        //        {
        //            _needLockMouse = false;
        //        }

        //        if ((isOverX || isOverY) && !_needLockMouse)
        //        {
        //            _needLockMouse = true;
        //            PInvoke.GetCursorPos(out _mouseLockPos);
        //        }

        //        if (_needLockMouse)
        //            PInvoke.SetCursorPos(_mouseLockPos.X, _mouseLockPos.Y);
        //    }
        //}


        // 两个轴向分别锁定，有点bug，在边界外点击时还是可以左右或者上下移动。
        //private bool _isLockedX;
        //private bool _isLockedY;

        //private void Container_MouseMove(object sender, MouseEventArgs e)
        //{
        //    if (e.LeftButton == MouseButtonState.Released)
        //    {
        //        _isLockedX = false;
        //        _isLockedY = false;
        //    }

        //    if (e.LeftButton == MouseButtonState.Pressed)
        //    {
        //        var pos = e.GetPosition(MainBorder);
        //        int mouseX = (int)pos.X;
        //        int mouseY = (int)pos.Y;

        //        bool isOverX = !CheckRange(mouseX, MainBorder.Width);
        //        bool isOverY = !CheckRange(mouseY, MainBorder.Height);

        //        if (!isOverX && !isOverY)
        //        {
        //            _isLockedX = false;
        //            _isLockedY = false;
        //        }

        //        if (isOverX || isOverY)
        //        {
        //            PInvoke.GetCursorPos(out var realPos);

        //            if (isOverX && !_isLockedX)
        //            {
        //                _isLockedX = true;
        //                _mouseLockPos.X = realPos.X;
        //            }
        //            if (isOverY && !_isLockedY)
        //            {
        //                _isLockedY = true;
        //                _mouseLockPos.Y = realPos.Y;
        //            }

        //            if (!isOverX && _isLockedX)
        //            {
        //                _isLockedX = false;
        //            }

        //            if (!isOverY && _isLockedY)
        //            {
        //                _isLockedY = false;
        //            }

        //            if (!_isLockedX)
        //                _mouseLockPos.X = realPos.X;

        //            if (!_isLockedY)
        //                _mouseLockPos.Y = realPos.Y;

        //            PInvoke.SetCursorPos(_mouseLockPos.X, _mouseLockPos.Y);
        //        }
        //    }
        //}

        #endregion

    }
}