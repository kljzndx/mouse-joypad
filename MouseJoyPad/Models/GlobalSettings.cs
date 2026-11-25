using CommunityToolkit.Mvvm.ComponentModel;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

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
                cfg = Init();
                cfg.Save();
            }
            return cfg;
        }

        private static GlobalSettings Init()
        {
            LayoutInfo lInfo = new("Default",
                [
                    KeysContainer.CreateDpad(),
                    KeysContainer.CreateEmpty(),
                    new(ContainerType.List, [KeyInfo.CreateEmpty(), new(KeyType.Single, [KeyCode.VcL]), KeyInfo.CreateEmpty()]),
                    new(ContainerType.List, [new(KeyType.Single, [KeyCode.VcO]), KeyInfo.CreateEmpty(), new(KeyType.Single, [KeyCode.VcJ])]),
                    new(ContainerType.List, [KeyInfo.CreateEmpty(), new(KeyType.Single, [KeyCode.VcK]), KeyInfo.CreateEmpty()]),
                ]);

            return new(30, 30, 13,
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

        public void Save()
        {
            string json = JsonConvert.SerializeObject(this, JsonConvertSettings);
            File.WriteAllText(CfgFilePath, json);
        }
    }
}
