using System.Collections;
using System.Collections.Generic;
namespace MetroidDX.Player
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
