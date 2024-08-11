using System.Collections;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class SpikeGrass : GroundElement, IBurner
    {
        [SerializeField] protected BurnEffect burnEffect;
        Coroutine burnCoroutine;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                var slowableComponents = other.GetComponentsInParent<ISlowable>();
                slowData.ApplySlow(slowableComponents);
                ApplyBurnEffect(burnEffect, other.GetComponentInParent<PlayerHealth>());
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                RemoveBurnEffect(burnEffect);
                var slowableComponents = other.GetComponentsInParent<ISlowable>();
                slowData.RevokeSlow(slowableComponents);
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
            if (burnCoroutine != null)
                StopCoroutine(burnCoroutine);

        }
    }
}