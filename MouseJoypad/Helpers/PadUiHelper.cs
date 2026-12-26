using MouseJoypad.Models;

using System;
using System.Collections.Generic;
using System.Text;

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
}
