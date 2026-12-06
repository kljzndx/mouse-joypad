using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace MouseJoypad.Models
{
    public enum ContainerType
    {
        Empty,
        List,
        Dpad
    }

    public class KeysContainer
    {
        public static KeysContainer CreateEmpty() => new(ContainerType.Empty, [KeyInfo.CreateEmpty()]);
        public static KeysContainer CreateDpad() => new(ContainerType.Dpad, [KeyInfo.CreateDpad()]);

        public KeysContainer(ContainerType type, List<KeyInfo> items)
        {
            switch (type)
            {
                case ContainerType.Empty:
                    if (items.Count != 1 || items[0].Type != KeyType.Empty)
                        throw new Exception("Items 列表必须包含一个空按键");
                    break;
                case ContainerType.List:
                    if (items.Count == 0)
                        throw new Exception("Items 列表不能为空");
                    if (items.Any(i => i.Type == KeyType.Dpad))
                        throw new Exception("Items 列表不能包含方向键");
                    break;
                case ContainerType.Dpad:
                    if (!(items.Count == 1 && items[0].Type == KeyType.Dpad))
                        throw new Exception("Items 列表必须恰好包含一个方向键");
                    break;
                default:
                    throw new Exception("未知的 ContainerType 类型");
            }

            Type = type;
            Items = items;
        }

        public ContainerType Type { get; }
        public List<KeyInfo> Items { get; set; }
    }

    public class LayoutInfo
    {
        public LayoutInfo(string name, List<KeysContainer> items)
        {
            Name = name;
            Items = items;
        }

        public string Name { get; set; }
        public List<KeysContainer> Items { get; set; }
    }
}
