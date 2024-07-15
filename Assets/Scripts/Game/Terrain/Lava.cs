using System.Collections;
using MetroidDX.Events;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class Lava : Liquid, IBurnable
    {
        [SerializeField] protected BurnEffect burnEffect;
        Coroutine burnCoroutine;
        PlayerHealth playerHealth;
        protected new void OnEnable()
        {
            PlayerEvents.current.OnVariaSelected += PlayerUsingVaria;
        }
        new void OnTriggerEnter2D(Collider2D col)
        {
            base.OnTriggerEnter2D(col);
            if (col.CompareTag(Utilities.playerTag))
            {
                playerHealth = col.GetComponentInParent<PlayerHealth>();
                ApplyBurnEffect(burnEffect, playerHealth);
            }
        }
        new void OnTriggerExit2D(Collider2D col)
        {
            base.OnTriggerExit2D(col);
            if (col.CompareTag(Utilities.playerTag))
                RemoveBurnEffect(burnEffect);
        }
        private void PlayerUsingVaria(bool isUsing)
        {
            if (playerInside)
                if (isUsing)
                    RemoveBurnEffect(burnEffect);
                else
                    ApplyBurnEffect(burnEffect, playerHealth);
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