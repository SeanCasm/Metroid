using System.Collections;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Interactable
{
    public class BurnDamagePlayer : MonoBehaviour, IBurner
    {
        [SerializeField] BurnEffect burnEffect;
        [SerializeField] SlowData slowData;
        ISlowable[] playerSlowable;
        Coroutine burnCoroutine;
        bool slowApplied;
        private void OnDisable()
        {
            RemoveBurnEffect(burnEffect);
            RemoveSlow();
        }
        void RemoveSlow()
        {
            if (slowApplied)
            {
                slowApplied = false;
                slowData.RevokeSlow(playerSlowable);
            }
        }
        public void ApplyBurnEffect(BurnEffect burnEffect, PlayerHealth playerHealth)
        {
            bool isEffectApplied = playerHealth.TryApplyBurnEffect(burnEffect.type);
            if (isEffectApplied)
            {
                playerSlowable ??= playerHealth.GetComponentsInChildren<ISlowable>();
                slowData.ApplySlow(playerSlowable);
                slowApplied = true;
                burnCoroutine = StartCoroutine(BurnPlayer(burnEffect, playerHealth));
            }
        }

        public void RemoveBurnEffect(BurnEffect burnEffect)
        {
            if (burnCoroutine != null)
                StopCoroutine(burnCoroutine);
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

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                playerSlowable ??= other.GetComponentsInParent<ISlowable>();
                var health = other.GetComponentInParent<PlayerHealth>();
                ApplyBurnEffect(burnEffect, health);
                slowData.ApplySlow(playerSlowable);
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                slowData.RevokeSlow(playerSlowable);
                RemoveBurnEffect(burnEffect);
            }
        }
    }
}