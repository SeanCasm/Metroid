using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class SpikeGrass : MonoBehaviour
    {
        [SerializeField] int damage;
        [SerializeField] float rate;
        IBurnable burnable;
        JumpController jumpController;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                burnable ??= other.GetComponentInParent<PlayerHealth>();
                if (!jumpController)
                    jumpController = other.GetComponentInParent<JumpController>();
                jumpController.CanJump = false;
                Burn burn = new(gameObject.GetInstanceID(), BurnType.Another);
                burnable.TakeByBurn(damage, rate, burn);
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                burnable.StopBurn(gameObject.GetInstanceID());
                burnable = null;
                jumpController.CanJump = true;
                StopAllCoroutines();
            }
        }
    }
}