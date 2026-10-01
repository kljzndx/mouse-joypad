using SharpHook.Data;

using System;
using System.Collections.Generic;
using System.Text;

namespace MouseJoyPad.Models
{
    public class KeyInfo
    {
        public KeyInfo(string fullName, List<KeyCode> keys)
        {
            FullName = fullName;
            Keys = keys;
        }

        public string FullName { get; set; }
        public List<KeyCode> Keys { get; set; }
    }
}
