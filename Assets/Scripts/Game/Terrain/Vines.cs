using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class Vines : MonoBehaviour
    {
        JumpController jumpController;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                if (!jumpController)
                    jumpController = other.GetComponentInParent<JumpController>();
                jumpController.CanJump = false;
                jumpController.StopJump();
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                jumpController.CanJump = true;
            }
        }
    }
}
