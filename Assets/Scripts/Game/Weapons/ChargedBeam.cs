using MetroidDX.Scriptables;
using UnityEngine;

namespace MetroidDX.Player.Weapon
{
    public class ChargedBeam : Projectil
    {
        [SerializeField] ChargeConfig chargeConfig;
        public ChargeConfig ChargeConfig => chargeConfig;
    }
}