using System.Collections.Generic;
using UnityEngine;

namespace MetroidDX.Player
{
    public class PlayerPowerState : MonoBehaviour
    {
        public PowerState currentPower = PowerState.None;
    }
    public enum PowerState
    {
        None, SpeedBooster, Shinespark, ScrewAttack
    }
}