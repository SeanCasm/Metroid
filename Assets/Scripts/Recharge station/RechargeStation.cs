using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.UI;
using MetroidDX.Player;
using MetroidDX.Player.Gun;
using MetroidDX.Player.Health;
using UnityEngine;

namespace MetroidDX.Game.Scenario
{
    public class RechargeStation : Station
    {
        [SerializeField] RechargeType rechargeType;
        [SerializeField] float timeCharging = 2f;
        private PlayerHealth playerHealth;
        private HandCannon handCannon;
        delegate void rechargeMethod(int amount);
        new void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                if (groundChecker == null)
                    groundChecker = other.GetComponentInParent<Player.GroundChecker>();

                if (pCont == null)
                    pCont = other.GetComponentInParent<PlayerController>();

                if (groundChecker.isGrounded && pCont.groundState == GroundState.Stand)
                {
                    if (rechargeType == RechargeType.Health)
                        playerHealth = other.GetComponentInParent<PlayerHealth>();
                    else
                        handCannon = other.GetComponentInParent<HandCannon>();

                    if (playerHealth != null && playerHealth.healthRemaining > 0)
                    {
                        base.OnTriggerEnter2D(other);
                        animator.SetBool("Activate", true);
                        StartCoroutine(Recharge(playerHealth.healthRemaining));
                    }
                    else
                    if (handCannon != null && !handCannon.limitedAmmo[0].isFullCapacity)
                    {
                        base.OnTriggerEnter2D(other);
                        animator.SetBool("Activate", true);
                        StartCoroutine(Recharge(handCannon.AmmoRemaining(0)));
                    }
                }
            }
        }
        IEnumerator Recharge(int amount)
        {
            rechargeMethod r = rechargeType == RechargeType.Health
            ?
            playerHealth.AddHealth
            :
            handCannon.UpdateMissiles;

            yield return new WaitForSeconds(.25f);
            for (int i = 0; i <= amount; i++)
            {
                r(1);
                yield return new WaitForSeconds(timeCharging / amount);
            }
            yield return new WaitForSeconds(.25f);
            RechargeCompleted(rechargeType == RechargeType.Health ? "Health" : "Missiles");
        }
        private void RechargeCompleted(string msg)
        {
            MessageHandler.instance.SetMessage($"{msg} fully reloaded");
            base.EnableInputs();
            base.DisableArms();
            animator.SetBool("Activate", false);
        }
    }
    public enum RechargeType
    {
        Health, Missile
    }
}
