using SharpHook.Data;

using System;
using System.Collections.Generic;
using System.Text;

namespace MouseJoyPad.Helpers
{
    public static class KeyCodeHelper
    {
        public static string ToNameString(this KeyCode key)
        {
            return key.ToString().Replace("Vc", "");
        }
    }
}
