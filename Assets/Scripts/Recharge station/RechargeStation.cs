using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.UI;
using MetroidDX.Player;
using MetroidDX.Player.Health;
using UnityEngine;

namespace MetroidDX.Game.Scenario
{
    public class RechargeStation : Station
    {
        [SerializeField] RechargeType rechargeType;
        [SerializeField] Sprite icon;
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
                        animator.SetBool("Activate", true);
                        StartCoroutine(RechargeHealth());
                    }
                    else
                    if (handCannon != null && !handCannon.limitedAmmo[0].isFullCapacity)
                    {
                        base.OnTriggerEnter2D(other);
                        animator.SetBool("Activate", true);
                        StartCoroutine(Recharge());
                    }
                }
            }
        }
        IEnumerator RechargeHealth()
        {
            yield return new WaitForSeconds(.25f);
            while (true)
            {
                playerHealth.Add(1);
                yield return new WaitForSeconds(.025f);
                if (playerHealth.HasMaxHealth)
                    break;
            }
            yield return new WaitForSeconds(.25f);
            RechargeCompleted("Health");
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
            RechargeCompleted("Missiles");
        }
        private void RechargeCompleted(string msg)
        {
            MessageHandler.instance.SetMessage($"{msg} fully reloaded", 5f, icon);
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
