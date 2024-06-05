using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class Vines : GroundElement
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                if (!jumpController)
                    jumpController = other.GetComponentInParent<JumpController>();
                playerISlowable ??= other.GetComponentInParent<ISlowable>();
                playerISlowable.ApplySlow(slowData);
                jumpController.CanJump = false;
                jumpController.StopJump();
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                jumpController.CanJump = true;
                playerISlowable.RevokeSlow(slowData);
                playerISlowable = null;
            }
        }
    }
}
