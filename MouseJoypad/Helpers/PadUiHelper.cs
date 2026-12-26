using MouseJoypad.Models;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;

namespace MouseJoypad.Helpers
{
    public static class PadUiHelper
    {
        public static string ToNameString(this ContainerType val)
        {
            switch (val)
            {
                case ContainerType.List:
                    return "键位列表";
                case ContainerType.Dpad:
                    return "方向键";
                default:
                    throw new NotImplementedException("未知的 Container 类型");
            }
        }

        public static string ToNameString(this KeyType val)
        {
            switch (val)
            {
                case KeyType.Empty:
                    return "空白";
                case KeyType.Single:
                    return "按键";
                case KeyType.Dpad:
                    return "方向键";
                default:
                    throw new NotImplementedException("未知的 KeyInfo 类型");
            }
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
                        throw new NotImplementedException("未知的 KeyInfo 类型");
                }
            }

            return rs.TrimEnd('$').Replace("$", "]+[") + "]";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
