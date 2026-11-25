using MouseJoyPad.Helpers;

using SharpHook.Data;

using System;
using System.Collections.Generic;
using System.Text;

namespace MouseJoyPad.Models
{
    public enum KeyType
    {
        Empty,
        Single,
        Dpad
    }

    public class KeyInfo
    {
        public static KeyInfo CreateEmpty() => new(KeyType.Empty, "", []);
        public static KeyInfo CreateSingle(KeyCode key) => new(KeyType.Single, key.ToNameString(), [key]);
        public static KeyInfo CreateSingle(List<KeyCode> keys) => new(KeyType.Single, keys.ToAllNameString(), keys);
        public static KeyInfo CreateSingle(List<KeyCode> keys, string name) => new(KeyType.Single, name, keys);
        public static KeyInfo CreateDpad() => new(KeyType.Dpad, "", [KeyCode.VcW, KeyCode.VcS, KeyCode.VcA, KeyCode.VcD]);

        public KeyInfo(KeyType type, string fullName, List<KeyCode> keys)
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
            FullName = fullName;
            Keys = keys;
        }

        public KeyType Type { get; }
        public string FullName { get; set; }
        public List<KeyCode> Keys { get; set; }
    }
}
