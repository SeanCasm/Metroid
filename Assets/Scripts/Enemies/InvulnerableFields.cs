using System;

namespace MetroidDX.Enemies
{
    [Serializable]
    public struct InvulnerableFields
    {
        public bool missiles, supers, beams, bombs, powerBombs, freeze, plasma, charge, spazer;
        public void FullInv(bool invAll)
        {
            missiles = supers = beams = bombs = powerBombs = freeze = plasma = charge = spazer = invAll;
        }
    }
}