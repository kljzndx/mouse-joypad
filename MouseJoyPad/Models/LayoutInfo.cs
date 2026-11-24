using System;
using System.Collections.Generic;
using System.Text;

namespace MouseJoyPad.Models
{
    public enum ContainerType
    {
        Empty,
        List,
        Dpad
    }

    public class KeysContainer
    {
        public KeysContainer(ContainerType type, List<KeyInfo> items)
        {
            Type = type;
            Items = items;
        }

        public KeysContainer(ContainerType type) : this(type, [])
        {
        }

        public ContainerType Type { get; set; }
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
