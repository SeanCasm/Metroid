using System.Collections;
using MetroidDX.Player;
using MetroidDX.Player.Health;
using UnityEngine;

namespace MetroidDX.Game.Scenario
{
    public class RechargeStation : Station
    {
        [SerializeField] RechargeType rechargeType;
        private PlayerHealth playerHealth;
        private HandCannon handCannon;
        new void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                if (groundChecker == null)
                    groundChecker = other.GetComponentInParent<Player.GroundChecker>();

                if (pCont == null)
                    pCont = other.GetComponentInParent<PlayerController>();

                if (groundChecker.isGrounded && pCont.GroundState == GroundState.Stand)
                {
                    if (rechargeType == RechargeType.Health)
                        playerHealth = other.GetComponentInParent<PlayerHealth>();
                    else
                        handCannon = other.GetComponentInParent<HandCannon>();

                    if (playerHealth != null && !playerHealth.HasMaxHealth)
                    {
                        base.OnTriggerEnter2D(other);
                        base.EnableAnimation();
                        StartCoroutine(RechargeHealth());
                    }
                    else
                    if (handCannon != null && !handCannon.limitedAmmo[0].isFullCapacity)
                    {
                        base.OnTriggerEnter2D(other);
                        base.EnableAnimation();
                        StartCoroutine(Recharge());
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
                // print($"Current Health: {playerHealth.MyHealth * (playerHealth.CurrentETanks + 1)} / Max health: {playerHealth.HealthRounds * playerHealth.maxHealth}");
                if (playerHealth.HasMaxHealth)
                    break;
            }
            yield return new WaitForSeconds(.25f);
            base.Completed("Health fully reloaded");
        }
        IEnumerator Recharge()
        {
            yield return new WaitForSeconds(.25f);
            while (true)
            {
                handCannon.UpdateMissiles(1);
                yield return new WaitForSeconds(.025f);
                if (handCannon.AmmoRemaining(0) == 0)
                    break;
            }
            yield return new WaitForSeconds(.25f);
            base.Completed("Missiles fully reloaded");
        }

    }
    public enum RechargeType
    {
        Health, Missile
    }
}
