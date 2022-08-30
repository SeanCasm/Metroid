using MetroidDX.Player.Gun;
using MetroidDX.Player.PowerUps;
using UnityEngine;
namespace MetroidDX.Player
{
    /// <summary>
    /// Useful between player controller scripts, don't used for any kind of reference
    /// in the rest of the game.
    /// </summary>
    public class ControllerConnector : MonoBehaviour
    {
        public static ControllerConnector current;
        public PlayerController playerController;
        public JumpController jumpController;
        public PlayerStatusBehaviour playerStatusBehaviour;
        public PlayerControllerBehaviour pCBehaviour;
        public Shinespark shinespark;
        public HandCannon handCannon;
        private void Awake()
        {
            current = this;
        }
    }
}