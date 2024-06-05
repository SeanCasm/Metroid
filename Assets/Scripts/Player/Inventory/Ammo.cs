using System;

namespace MetroidDX.Player
{
    [System.Serializable]
    public class Ammo
    {
        public bool IsSelected { get; protected set; }
        public string itemName;
        public Ammo()
        {

        }
        public Ammo(bool selected, string name)
        {
            IsSelected = selected;
            itemName = name;
        }
    }
}
