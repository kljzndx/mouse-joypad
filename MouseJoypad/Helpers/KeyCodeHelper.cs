using MouseJoypad.Models;

using SharpHook.Data;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using System.Windows.Input;

namespace MouseJoypad.Helpers
{
    public static class KeyCodeHelper
    {
        public static string ToNameString(this KeyCode key)
        {
            return key.ToString().Replace("Vc", "");
        }

        public static string ToAllNameString(this IEnumerable<KeyCode> keys)
        {
            string allName = "";
            foreach (KeyCode key in keys)
                allName += key.ToNameString() + "+";

            allName = allName.TrimEnd('+');

            return allName;
        }
    }
}
