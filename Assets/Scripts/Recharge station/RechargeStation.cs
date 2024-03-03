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
                bool hasHealth = other.transform.root.TryGetComponent(out playerHealth);
                if (!hasHealth || playerHealth.HasMaxHealth)
                    return;

                base.OnTriggerEnter2D(other);

                if (IsPreparedToInteract)
                {
                    base.EnableAnimation();
                    StartCoroutine(RechargeHealth());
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
