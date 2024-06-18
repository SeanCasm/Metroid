using System.Collections;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class SpikeGrass : GroundElement, IBurnable
    {
        Coroutine burnCoroutine;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                if (!jumpController)
                    jumpController = other.GetComponentInParent<JumpController>();
                jumpController.CanJump = false;
                ApplyBurnEffect(burnEffect, other.GetComponentInParent<PlayerHealth>());
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                RemoveBurnEffect(burnEffect);
                jumpController.CanJump = true;
            }
        }
        public void ApplyBurnEffect(BurnEffect burnEffect, PlayerHealth playerHealth)
        {
            bool isEffectApplied = playerHealth.TryApplyBurnEffect(burnEffect.type);
            if (isEffectApplied)
                burnCoroutine = StartCoroutine(BurnPlayer(burnEffect, playerHealth));
        }

        public IEnumerator BurnPlayer(BurnEffect burnEffect, PlayerHealth playerHealth)
        {
            float elapsed = 0;
            while (elapsed < burnEffect.duration)
            {
                playerHealth.Burn(burnEffect.damagePerTick);
                yield return new WaitForSeconds(burnEffect.damageRate);
                elapsed += burnEffect.damageRate;
            }
        }

        public void RemoveBurnEffect(BurnEffect burnEffect)
        {
            StopCoroutine(burnCoroutine);

        }
    }
}