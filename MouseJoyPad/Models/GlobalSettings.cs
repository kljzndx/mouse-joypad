using CommunityToolkit.Mvvm.ComponentModel;

using SharpHook.Data;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace MouseJoyPad.Models
{
    public partial class GlobalSettings : ObservableObject
    {
        [ObservableProperty]
        public partial bool EnableFloatDpad { get; set; }
        [ObservableProperty]
        public partial KeyCode FloatDpadWakeKey { get; set; }
        [ObservableProperty]
        public partial KeyInfo FloatDpadLayout { get; set; }

        [ObservableProperty]
        public partial int CurrentLayoutId { get; set; }
        public ObservableCollection<LayoutInfo> Layouts { get; }
    }
}
