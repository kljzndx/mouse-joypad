using CommunityToolkit.Mvvm.ComponentModel;

using Newtonsoft.Json;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

    public partial class KeysContainer : ObservableObject
    {
        public static KeysContainer CreateEmpty() => new(ContainerType.Empty, [KeyInfo.CreateEmpty()]);
        public static KeysContainer CreateDpad() => new(ContainerType.Dpad, [KeyInfo.CreateDpad()]);

        public KeysContainer(ContainerType type, IList<KeyInfo> items)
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
            Items = new(items);
        }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(StrType))]
        public partial ContainerType Type { get; private set; }
        [ObservableProperty]
        public partial ObservableCollection<KeyInfo> Items { get; set; }

        [JsonIgnore]
        public string StrType
        {
            get
            {
                switch (Type)
                {
                    case ContainerType.Empty:
                        return "空白";
                    case ContainerType.List:
                        return "单键列表";
                    case ContainerType.Dpad:
                        return "方向键";
                    default:
                        throw new NotImplementedException("未知的 ContainerType 类型");
                }
            }
        }
    }

    public partial class LayoutInfo : ObservableObject
    {
        public LayoutInfo(string name, IList<KeysContainer> items)
        {
            Name = name;
            Items = new(items);
        }

        [ObservableProperty]
        public partial string Name { get; set; }
        [ObservableProperty]
        public partial ObservableCollection<KeysContainer> Items { get; set; }
    }
}
