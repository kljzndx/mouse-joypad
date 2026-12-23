using CommunityToolkit.Mvvm.ComponentModel;

using MouseJoypad.Helpers;

using SharpHook.Data;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace MouseJoypad.Models
{
    public enum KeyType
    {
        Empty,
        Single,
        Dpad
    }

    public partial class KeyInfo : ObservableObject
    {
        public static KeyInfo CreateEmpty() => new(KeyType.Empty, "", []);
        public static KeyInfo CreateSingle() => CreateSingle(KeyCode.VcA);
        public static KeyInfo CreateSingle(KeyCode key) => new(KeyType.Single, key.ToNameString(), [key]);
        public static KeyInfo CreateSingle(List<KeyCode> keys) => new(KeyType.Single, keys.ToAllNameString(), keys);
        public static KeyInfo CreateSingle(List<KeyCode> keys, string name) => new(KeyType.Single, name, keys);
        public static KeyInfo CreateDpad() => new(KeyType.Dpad, "", [KeyCode.VcW, KeyCode.VcS, KeyCode.VcA, KeyCode.VcD]);

        public KeyInfo(KeyType type, string name, IList<KeyCode> keys)
        {
            switch (type)
            {
                case KeyType.Empty:
                    if (keys.Count != 0)
                        throw new Exception("Keys 列表不是空的");
                    break;
                case KeyType.Single:
                    if (keys.Count == 0)
                        throw new Exception("Keys 列表不能为空");
                    break;
                case KeyType.Dpad:
                    if (keys.Count != 4)
                        throw new Exception("Keys 列表必须恰好包含4个按键");
                    break;
                default:
                    throw new Exception("未知的 KeyType 类型");
            }

            Type = type;
            Name = name;
            Keys = new(keys);
        }

        [ObservableProperty]
        public partial KeyType Type { get; private set; }
        [ObservableProperty]
        public partial string Name { get; set; }
        [ObservableProperty]
        public partial ObservableCollection<KeyCode> Keys { get; set; }

        public void NotifyUi_Keys() => OnPropertyChanged(nameof(Keys));

        public void ChangeType(KeyType type)
        {
            Type = type;

            switch (type)
            {
                case KeyType.Empty:
                    Keys = new();
                    break;
                case KeyType.Single:
                    Keys = new([KeyCode.VcA]);
                    break;
                case KeyType.Dpad:
                    throw new Exception("不可将单个键位转换为 Dpad 类型");
                default:
                    throw new NotImplementedException("未知的 KeyUi 类型");
            }
        }
    }
}
