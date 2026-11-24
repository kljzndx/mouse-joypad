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
        public static KeyInfo CreateDpad() => new(KeyType.Dpad, "", [KeyCode.VcW, KeyCode.VcS, KeyCode.VcA, KeyCode.VcD]);

        public KeyInfo(KeyType keyType, string fullName, List<KeyCode> keys)
        {
            Type = keyType;
            FullName = fullName;
            Keys = keys;
        }

        public KeyInfo(KeyType keyType, List<KeyCode> keys) : this(keyType, keys.ToAllNameString(), keys)
        {
        }

        public KeyInfo(KeyType keyType) : this(keyType, "", [])
        {
        }


        public KeyType Type { get; set; }
        public string FullName { get; set; }
        public List<KeyCode> Keys { get; set; }
    }
}
