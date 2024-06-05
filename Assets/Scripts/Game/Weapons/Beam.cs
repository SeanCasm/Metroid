using MetroidDX.Scriptables;
using UnityEngine;
namespace MetroidDX.Player.Weapon
{
    public class Beam : Projectil
    {
        [SerializeField] ChargeConfig chargeConfig;
        public ChargeConfig ChargeConfig => chargeConfig;
    }
}