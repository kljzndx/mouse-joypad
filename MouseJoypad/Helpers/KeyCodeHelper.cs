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

        public static string ToAllNameString(this IEnumerable<KeyCode> keys, bool isShort = false)
        {
            string allName = "";
            foreach (KeyCode key in keys)
                allName += key.ToNameString() + "$";

            allName = allName.TrimEnd('$').Replace("$", isShort ? "+" : " + ");

            return allName;
        }
    }

    public class KeyListToStringCoverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is KeyCode key)
                return key.ToNameString();
            if (value is IEnumerable<KeyCode> keys)
                return keys.ToAllNameString(true);
            return "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
