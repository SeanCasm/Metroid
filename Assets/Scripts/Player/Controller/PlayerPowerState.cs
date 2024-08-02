using UnityEngine;

namespace MetroidDX.Player
{
    public class PlayerPowerState : MonoBehaviour
    {
        public PowerState currentPower = PowerState.None;
        public void EnableMorphShield()
        {
            currentPower = PowerState.MorphShield;
        }
        public void DisableMorphShield()
        {
            currentPower = PowerState.MorphShield;
        }
        public void SetSpeedBooster()
        {
            currentPower = PowerState.SpeedBooster;
        }
        public void GetOutScrewAttack()
        {
            if (currentPower == PowerState.ScrewAttack)
                currentPower = PowerState.None;
        }
    }
    public enum PowerState
    {
        None, SpeedBooster, Shinespark, ScrewAttack, MorphShield
    }
}