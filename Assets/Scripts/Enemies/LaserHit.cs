using System.Collections;
using MetroidDX.Player;
using UnityEngine;

namespace MetroidDX.Game.Interactable
{
    public class LaserHit : MonoBehaviour
    {
        [SerializeField] float rateInSeconds;
        bool playerInside;
        ISlowable playerController;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                var health = other.GetComponentInParent<PlayerHealth>();
                playerController = other.GetComponentInParent<ISlowable>();
                playerController.ApplySlow(.5f);
                playerInside = true;
                StartCoroutine(Hit(health));
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerController.RevokeSlow();
                playerInside = false;
            }
        }
        IEnumerator Hit(PlayerHealth health)
        {
            while (playerInside)
            {
                if (!health.inv.laser)
                    health.TakeByBurn(1);
                yield return new WaitForSeconds(rateInSeconds);
            }
        }
    }
}
