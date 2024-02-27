using System.Collections;
using MetroidDX.Player;
using UnityEngine;

namespace MetroidDX.Game.Scenario
{
    public class RechargeStation : Station
    {
        private PlayerHealth playerHealth;
        new void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                base.OnTriggerEnter2D(other);

                if (IsPreparedToInteract)
                {
                    playerHealth = other.GetComponentInParent<PlayerHealth>();

                    if (playerHealth != null && !playerHealth.HasMaxHealth)
                    {
                        base.EnableAnimation();
                        StartCoroutine(RechargeHealth());
                    }
                }
            }
        }
        IEnumerator RechargeHealth()
        {
            yield return new WaitForSeconds(StartAudioLenght);
            while (true)
            {
                playerHealth.Add(1);
                yield return new WaitForSeconds(.025f);
                if (playerHealth.HasMaxHealth)
                    break;
            }
            yield return new WaitForSeconds(.25f);
            base.Completed("Health fully reloaded");
        }

    }
}
