using UnityEngine;

namespace MetroidDX.Player
{
    public class PlayerPowerState : MonoBehaviour
    {
        public PowerState currentPower = PowerState.None;
        public void SetSpeedBooster()
        {
            currentPower = PowerState.SpeedBooster;
        }
    }
    public enum PowerState
    {
        None, SpeedBooster, Shinespark, ScrewAttack
    }
}