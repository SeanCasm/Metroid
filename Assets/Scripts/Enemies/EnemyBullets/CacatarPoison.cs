using System.Collections;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class CacatarPoison : MonoBehaviour, IBurnable
    {
        [Header("Damage settings")]
        [SerializeField] BurnEffect burnEffect;
        Transform parent;
        public void OnPlayerCollision()
        {
            parent = transform.parent;
            transform.SetParent(null);
            var health = GameEssentials.current.playerHealth;
            ApplyBurnEffect(burnEffect, health);
        }
        public void ApplyBurnEffect(BurnEffect burnEffect, PlayerHealth playerHealth)
        {
            bool isEffectApplied = playerHealth.TryApplyBurnEffect(burnEffect.type);
            if (isEffectApplied)
                StartCoroutine(BurnPlayer(burnEffect, playerHealth));
        }
        public void RemoveBurnEffect(BurnEffect burnEffect)
        {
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
            transform.SetParent(parent);
        }
    }
}