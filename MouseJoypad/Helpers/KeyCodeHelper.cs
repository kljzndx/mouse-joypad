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

    public class KeyListToStringCoverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is KeyCode key)
                return key.ToNameString();
            if (value is IEnumerable<KeyCode> keys)
                return keys.ToAllNameString();
            return "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class KeyInfoListToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not IEnumerable<KeyInfo> items)
                return "";

            string rs = "[";
            string add = "$";

            foreach (var item in items)
            {
                switch (item.Type)
                {
                    case KeyType.Empty:
                        rs += "#" + add;
                        break;
                    case KeyType.Single:
                        rs += item.Name + add;
                        break;
                    case KeyType.Dpad:
                        rs += item.Keys.ToAllNameString() + add;
                        break;
                    default:
                        throw new NotImplementedException("未知的KeyInfo类型");
                }
            }

            return rs.TrimEnd('$').Replace("$", "] + [") + "]";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
