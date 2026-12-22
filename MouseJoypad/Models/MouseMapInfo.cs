using CommunityToolkit.Mvvm.ComponentModel;

using SharpHook.Data;

using System;
using System.Collections.Generic;
using System.Text;

namespace MouseJoypad.Models
{
    public partial class MouseMapInfo : ObservableObject
    {
        [ObservableProperty]
        public partial string Name { get; set; } = "";

        [ObservableProperty]
        public partial MouseButton? ReleaseStickKey { get; set; }

        [ObservableProperty]
        public partial bool IsStickModeAlwaysOff { get; set; }

        [ObservableProperty]
        public partial KeyInfo? LeftButtonMap { get; set; }
        [ObservableProperty]
        public partial KeyInfo? RightButtonMap { get; set; }
        [ObservableProperty]
        public partial KeyInfo? MiddleButtonMap { get; set; }
        [ObservableProperty]
        public partial KeyInfo? SideDownButtonMap { get; set; }
        [ObservableProperty]
        public partial KeyInfo? SideUpButtonMap { get; set; }
    }
}
