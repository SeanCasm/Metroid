using UnityEngine;
using UnityEngine.Events;

namespace MetroidDX.Player
{
    public class PlayerPowerState : MonoBehaviour
    {
        public UnityEvent<bool> onScrew;
        public PowerState currentPower = PowerState.None;
        public void EnableMorphShield()
        {
            currentPower = PowerState.MorphShield;
        }
        public void DisableMorphShield()
        {
            currentPower = PowerState.None;
        }
        public void SetSpeedBooster()
        {
            currentPower = PowerState.SpeedBooster;
        }
        public void EnableScrew()
        {
            print("XD");
            onScrew?.Invoke(true);
            currentPower = PowerState.ScrewAttack;
        }
        public void GetOutScrewAttack()
        {
            if (currentPower == PowerState.ScrewAttack)
            {
                onScrew?.Invoke(false);
                currentPower = PowerState.None;
            }
        }
    }
    public enum PowerState
    {
        None, SpeedBooster, Shinespark, ScrewAttack, MorphShield
    }
}