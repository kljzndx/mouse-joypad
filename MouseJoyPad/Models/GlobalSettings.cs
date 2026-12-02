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

namespace MouseJoyPad.Models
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
                cfg = new();
                cfg.Save();
            }
            return cfg;
        }

        public GlobalSettings()
        {
            KeyUiWidth = 30;
            KeyUiHeight = 30;
            KeyUiFontSize = 13;

            EnableFloatDpad = true;
            FloatDpadWakeKey = MouseButton.Button4;
            FloatDpadLayout = KeyInfo.CreateDpad();

            LayoutInfo lInfo = new("Default",
            [
                KeysContainer.CreateDpad(),
                KeysContainer.CreateEmpty(),
                new(ContainerType.List, [KeyInfo.CreateEmpty(), KeyInfo.CreateSingle(KeyCode.VcL), KeyInfo.CreateEmpty()]),
                new(ContainerType.List, [KeyInfo.CreateSingle(KeyCode.VcO), KeyInfo.CreateEmpty(), KeyInfo.CreateSingle(KeyCode.VcJ)]),
                new(ContainerType.List, [KeyInfo.CreateEmpty(), KeyInfo.CreateSingle(KeyCode.VcK), KeyInfo.CreateEmpty()]),
            ]);
            KeyboardLayouts = new([lInfo]);
            CurrentKeyboardId = 0;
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

        private int _currentKeyboardId;
        public int CurrentKeyboardId
        {
            get => _currentKeyboardId < KeyboardLayouts.Count ? _currentKeyboardId : KeyboardLayouts.Count - 1;
            set => SetProperty(ref _currentKeyboardId, value);
        }
        public ObservableCollection<LayoutInfo> KeyboardLayouts { get; set; }

        public void Save()
        {
            string json = JsonConvert.SerializeObject(this, JsonConvertSettings);
            File.WriteAllText(CfgFilePath, json);
        }
    }
}
