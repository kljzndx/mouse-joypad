using CommunityToolkit.Mvvm.ComponentModel;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;

using SharpHook.Data;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;

namespace MouseJoypad.Models
{
    public partial class GlobalSettings : ObservableObject
    {
        private static string CfgFilePath = Path.Join(Path.GetDirectoryName(Environment.ProcessPath), "config.json");
        private static JsonSerializerSettings JsonConvertSettings;

        static GlobalSettings()
        {
            JsonConvertSettings = new();
            JsonConvertSettings.Formatting = Formatting.Indented;
            JsonConvertSettings.Converters.Add(new StringEnumConverter());
        }

        public static GlobalSettings Load()
        {
            GlobalSettings? cfg = null;

            if (File.Exists(CfgFilePath))
            {
                string json = File.ReadAllText(CfgFilePath);
                cfg = JsonConvert.DeserializeObject<GlobalSettings>(json, JsonConvertSettings);
            }
            if (cfg == null)
            {
                cfg = Init();
                cfg.Save();
            }
            return cfg;
        }

        private static GlobalSettings Init()
        {
            var st = new GlobalSettings();

            st.KeyPressTick = 30;
            st.KeyLongPressDelay = 500;

            st.KeyUiWidth = 30;
            st.KeyUiHeight = 30;
            st.KeyUiFontSize = 13;

            st.EnableFloatDpad = true;
            st.FloatDpadWakeKey = MouseButton.Button3;
            st.FloatDpadLayout = KeyInfo.CreateDpad();

            st.CurrentMouseMapId = 0;
            st.MouseMapLayouts = new([new() { Name = "Default", ReleaseStickKey = MouseButton.Button5, LeftButtonMap = KeyInfo.CreateSingle(KeyCode.VcJ), RightButtonMap = KeyInfo.CreateSingle(KeyCode.VcK), SideDownButtonMap = KeyInfo.CreateSingle(KeyCode.VcEscape) }]);

            LayoutInfo lInfo = new("Default",
            [
                KeysContainer.CreateDpad(),
                KeysContainer.CreateEmpty(),
                new(ContainerType.List, [KeyInfo.CreateEmpty(), KeyInfo.CreateSingle(KeyCode.VcL), KeyInfo.CreateEmpty()]),
                new(ContainerType.List, [KeyInfo.CreateSingle(KeyCode.VcO), KeyInfo.CreateEmpty(), KeyInfo.CreateSingle(KeyCode.VcJ)]),
                new(ContainerType.List, [KeyInfo.CreateEmpty(), KeyInfo.CreateSingle(KeyCode.VcK), KeyInfo.CreateEmpty()]),
            ]);
            st.CurrentKeyboardId = 0;
            st.KeyboardLayouts = new([lInfo]);

            return st;
        }

        [JsonIgnore]
        [ObservableProperty]
        public partial bool DisableAllService { get; set; }

        [ObservableProperty]
        public partial int KeyPressTick { get; set; }
        [ObservableProperty]
        public partial int KeyLongPressDelay { get; set; }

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

        private int _currentKeyboardId;
        public int CurrentKeyboardId
        {
            get => GetId(_currentKeyboardId, KeyboardLayouts);
            set => SetProperty(ref _currentKeyboardId, value);
        }

        private int _currentMouseMapId;
        public int CurrentMouseMapId
        {
            get => GetId(_currentMouseMapId, MouseMapLayouts);
            set => SetProperty(ref _currentMouseMapId, value);
        }

        [ObservableProperty]
        public partial ObservableCollection<MouseMapInfo> MouseMapLayouts { get; set; } = new();
        [ObservableProperty]
        public partial ObservableCollection<LayoutInfo> KeyboardLayouts { get; set; } = new();

        public void NotifyUi_KeyboardLayouts() => OnPropertyChanged(nameof(KeyboardLayouts));

        private int GetId<T>(int val, ObservableCollection<T> list)
        {
            int rs = val;
            rs = rs < list.Count ? rs : 0;
            rs = rs >= 0 ? rs : list.Count - 1;
            rs = list.Count == 0 ? 0 : rs;
            return rs;
        }

        public void Save()
        {
            string json = JsonConvert.SerializeObject(this, JsonConvertSettings);
            File.WriteAllText(CfgFilePath, json);
        }
    }
}
