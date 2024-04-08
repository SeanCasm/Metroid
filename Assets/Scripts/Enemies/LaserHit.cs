using UnityEngine;

namespace MetroidDX.Game.Interactable
{
    public class LaserHit : MonoBehaviour
    {
        [SerializeField] float rateInSeconds;
        ISlowable playerController;
        IBurnable burnable;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                burnable ??= other.GetComponentInParent<IBurnable>();
                playerController = other.GetComponentInParent<ISlowable>();
                playerController.ApplySlow(.5f);
                burnable.TakeByBurn(1, rateInSeconds, burnType: BurnType.Laser);
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerController?.RevokeSlow();
                burnable?.StopBurn();
            }
        }
        private void OnDisable()
        {
            playerController?.RevokeSlow();
            burnable?.StopBurn();
        }
    }
}
