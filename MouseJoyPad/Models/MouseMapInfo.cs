using SharpHook.Data;

using System;
using System.Collections.Generic;
using System.Text;

namespace MouseJoyPad.Models
{
    public class MouseMapInfo
    {
        public string Name { get; set; } = "";

        public MouseButton? ResetPositionButton { get; set; }

        public KeyInfo? LeftButtonMap { get; set; }
        public KeyInfo? RightButtonMap { get; set; }
        public KeyInfo? MiddleButtonMap { get; set; }
        public KeyInfo? SideDownButtonMap { get; set; }
        public KeyInfo? SideUpButtonMap { get; set; }
    }
}
