using System.Collections;
using MetroidDX.Game.Weapon;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class GroundFire : StaticWeapon, IBurner
    {
        [SerializeField] BurnEffect burnEffect;
        Coroutine burnCoroutine;
        protected override void BackToGun()
        {
            StartCoroutine(Vanish());
        }
        private IEnumerator Vanish()
        {
            float count = transform.localScale.x;
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            while (count > 0)
            {
                transform.localScale = new Vector3(count, count);
                spriteRenderer.color = new(1, 1, 1, count);
                count -= Time.deltaTime;
                yield return null;
            }
            if (pooleable)
                base.BackToGun();
            else
                Destroy(gameObject);
        }
        protected override void TryHitPlayer(Collider2D collision)
        {
            ApplyBurnEffect(burnEffect, collision.GetComponentInParent<PlayerHealth>());
        }
        protected override void StopHittingPlayer(Collider2D collision)
        {
            RemoveBurnEffect(burnEffect);
        }

        public void ApplyBurnEffect(BurnEffect burnEffect, PlayerHealth playerHealth)
        {
            bool isEffectApplied = playerHealth.TryApplyBurnEffect(burnEffect.type);
            if (isEffectApplied)
                burnCoroutine = StartCoroutine(BurnPlayer(burnEffect, playerHealth));
        }

        public void RemoveBurnEffect(BurnEffect burnEffect)
        {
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
    }
}
