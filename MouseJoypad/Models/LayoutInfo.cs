using CommunityToolkit.Mvvm.ComponentModel;

using MouseJoypad.Helpers;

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
        List,
        Dpad
    }

    public partial class KeysContainer : ObservableObject
    {
        public static KeysContainer CreateEmpty() => new(ContainerType.List, [KeyInfo.CreateEmpty()]);
        public static KeysContainer CreateDpad() => new(ContainerType.Dpad, [KeyInfo.CreateDpad()]);

        public KeysContainer(ContainerType type, IList<KeyInfo> items)
        {
            switch (type)
            {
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
        public partial ContainerType Type { get; private set; }
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ItemsStr))]
        public partial ObservableCollection<KeyInfo> Items { get; set; }

        [JsonIgnore]
        public string ItemsStr
        {
            get
            {
                string rs = "";
                string add = "$";

                foreach (var item in Items)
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

                return rs.TrimEnd('$').Replace("$", " + ");
            }
        }

        public void Update_ItemsStr() => OnPropertyChanged(nameof(ItemsStr));

        public void ChangeType(ContainerType type)
        {
            Type = type;

            switch (type)
            {
                case ContainerType.List:
                    Items = new([KeyInfo.CreateEmpty()]);
                    break;
                case ContainerType.Dpad:
                    Items = new([KeyInfo.CreateDpad()]);
                    break;
                default:
                    throw new NotImplementedException("未知的 Container 类型");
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
