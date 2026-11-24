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
        public static GlobalSettings Init()
        {
            LayoutInfo lInfo = new("Default",
                [
                    new(ContainerType.Dpad, [KeyInfo.CreateDpad()]),
                    new(ContainerType.Empty),
                    new(ContainerType.List, [new(KeyType.Empty), new(KeyType.Single, [KeyCode.VcL]), new(KeyType.Empty)]),
                    new(ContainerType.List, [new(KeyType.Single, [KeyCode.VcO]), new(KeyType.Empty), new(KeyType.Single, [KeyCode.VcJ])]),
                    new(ContainerType.List, [new(KeyType.Empty), new(KeyType.Single, [KeyCode.VcK]), new(KeyType.Empty)]),
                ]);

            return new(true, MouseButton.Button4, KeyInfo.CreateDpad(), 0, [lInfo]);
        }

        public GlobalSettings(bool enableFloatDpad, MouseButton floatDpadWakeKey, KeyInfo floatDpadLayout, int currentLayoutId, IEnumerable<LayoutInfo> layouts)
        {
            EnableFloatDpad = enableFloatDpad;
            FloatDpadWakeKey = floatDpadWakeKey;
            FloatDpadLayout = floatDpadLayout;

            Layouts = new(layouts);
            CurrentLayoutId = currentLayoutId;
        }

        [ObservableProperty]
        public partial bool EnableFloatDpad { get; set; }
        [ObservableProperty]
        public partial MouseButton FloatDpadWakeKey { get; set; }
        [ObservableProperty]
        public partial KeyInfo FloatDpadLayout { get; set; }

        private int _currentLayoutId;
        public int CurrentLayoutId
        {
            get => _currentLayoutId;
            set => SetProperty(ref _currentLayoutId, value < Layouts.Count ? value : Layouts.Count - 1);
        }
        public ObservableCollection<LayoutInfo> Layouts { get; }
    }
}
