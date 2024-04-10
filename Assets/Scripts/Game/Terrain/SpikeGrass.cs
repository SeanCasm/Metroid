using System.Collections;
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
            if (other.CompareTag("Player"))
            {
                burnable ??= other.GetComponentInParent<PlayerHealth>();
                if (!jumpController)
                    jumpController = other.GetComponentInParent<JumpController>();
                jumpController.CanJump = false;
                burnable.TakeByBurn(damage, rate, burnType: BurnType.Another);
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                burnable.StopBurn();
                burnable = null;
                jumpController.CanJump = true;
                StopAllCoroutines();
            }
        }
    }
}