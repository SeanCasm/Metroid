using System;

namespace MetroidDX.Enemies
{
    [Serializable]
    public struct InvulnerableFields
    {
        public bool missiles, supers, beams, bombs;
        public bool powerBombs, freeze, plasma, charge;
        public bool spazer, screw, shinespark, speedBooster;
        public bool laser;
        public void FullInv(bool invAll)
        {
            speedBooster = screw = shinespark = missiles = supers = beams
            = bombs = powerBombs = freeze = plasma = charge = spazer = laser = invAll;
        }
    }
}