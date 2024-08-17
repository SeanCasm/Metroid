using UnityEngine;
using UnityEngine.Events;

namespace MetroidDX.Player
{
    public class PlayerPowerState : MonoBehaviour
    {
        public UnityEvent onScrew;
        public UnityEvent onScrewOut;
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
            onScrew?.Invoke();
            currentPower = PowerState.ScrewAttack;
        }
        public void GetOutScrewAttack()
        {
            if (currentPower == PowerState.ScrewAttack)
            {
                onScrewOut?.Invoke();
                currentPower = PowerState.None;
            }
        }
    }
    public enum PowerState
    {
        None, SpeedBooster, Shinespark, ScrewAttack, MorphShield
    }
}