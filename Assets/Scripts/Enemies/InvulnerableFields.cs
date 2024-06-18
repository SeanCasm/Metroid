using System;

namespace MetroidDX.Enemies
{
    [Serializable]
    public struct InvulnerableFields
    {
        public bool missiles, supers, beams, bombs;
        public bool powerBombs, freeze, plasma, charge;
        public bool spazer, screw, shinespark, speedBooster;
        public bool laser, drain, poison;
    }
}