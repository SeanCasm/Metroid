using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player.Gun;
using UnityEngine;
namespace MetroidDX.Player.Inventory
{
    public class Inventory
    {
        public bool selected { get; set; }
        public int iD { get; set; }
        public Inventory(bool selected, int iD)
        {
            this.selected = selected;
            this.iD = iD;
        }
    }
}
