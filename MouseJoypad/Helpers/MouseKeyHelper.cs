using MouseJoypad.Strings;

using SharpHook.Data;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;

namespace MouseJoypad.Helpers
{
    public static class MouseKeyHelper
    {
        public static List<MouseButton> MouseKeys = [MouseButton.Button1, MouseButton.Button3, MouseButton.Button2, MouseButton.Button5, MouseButton.Button4];

        public static string ToNameString(this MouseButton button)
        {
            switch (button)
            {
                case MouseButton.Button1:
                    return EnumStrings.MouseButton_1;
                case MouseButton.Button2:
                    return EnumStrings.MouseButton_2;
                case MouseButton.Button3:
                    return EnumStrings.MouseButton_3;
                case MouseButton.Button4:
                    return EnumStrings.MouseButton_4;
                case MouseButton.Button5:
                    return EnumStrings.MouseButton_5;
            }

            return "";
        }
    }

    public class MouseKeyToStringCoverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is MouseButton mb)
                return mb.ToNameString();

            return "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
