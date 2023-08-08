using System;

namespace MetroidDX.Enemies
{
    [Serializable]
    public struct InvulnerableFields
    {
        public bool missiles, supers, beams, bombs, powerBombs, freeze, plasma, charge, spazer, screw, shinespark;
        public void FullInv(bool invAll)
        {
            screw = shinespark = missiles = supers = beams = bombs = powerBombs = freeze = plasma = charge = spazer = invAll;
        }
    }
}