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
                    KeysContainer.CreateDpad(),
                    KeysContainer.CreateEmpty(),
                    new(ContainerType.List, [KeyInfo.CreateEmpty(), new(KeyType.Single, [KeyCode.VcL]), KeyInfo.CreateEmpty()]),
                    new(ContainerType.List, [new(KeyType.Single, [KeyCode.VcO]), KeyInfo.CreateEmpty(), new(KeyType.Single, [KeyCode.VcJ])]),
                    new(ContainerType.List, [KeyInfo.CreateEmpty(), new(KeyType.Single, [KeyCode.VcK]), KeyInfo.CreateEmpty()]),
                ]);

            return new(50, 50, 13,
                       true, MouseButton.Button4, KeyInfo.CreateDpad(),
                       0, [lInfo]);
        }

        public GlobalSettings(int keyUiWidth, int keyUiHeight, int keyUiFontSize, bool enableFloatDpad, MouseButton floatDpadWakeKey, KeyInfo floatDpadLayout, int currentLayoutId, IEnumerable<LayoutInfo> layouts)
        {
            KeyUiWidth = keyUiWidth;
            KeyUiHeight = keyUiHeight;
            KeyUiFontSize = keyUiFontSize;

            EnableFloatDpad = enableFloatDpad;
            FloatDpadWakeKey = floatDpadWakeKey;
            FloatDpadLayout = floatDpadLayout;

            Layouts = new(layouts);
            CurrentLayoutId = currentLayoutId;
        }

        [ObservableProperty]
        public partial int KeyUiWidth { get; set; }
        [ObservableProperty]
        public partial int KeyUiHeight { get; set; }
        [ObservableProperty]
        public partial int KeyUiFontSize { get; set; }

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
