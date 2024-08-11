using System.Collections;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Weapon
{
    public class PoisonousGas : MetroidDX.Enemies.Weapon, IBurner
    {
        [SerializeField] BurnEffect burnEffect;
        [SerializeField] SpriteRenderer[] spriteRenderer;
        Coroutine burnCoroutine;
        float elapsedTime = 0;
        private new void OnEnable()
        {
            base.OnEnable();
            for (int i = 0; i < spriteRenderer.Length; i++)
                spriteRenderer[i].color = Color.white;
            Invoke(nameof(BackToGun), Lifetime);
        }
        private void Update()
        {
            float alpha = Mathf.Lerp(1, 0, elapsedTime / Lifetime);
            for (int i = 0; i < spriteRenderer.Length; i++)
                spriteRenderer[i].color = new(1, 1, 1, alpha);
            elapsedTime += Time.deltaTime;
        }
        private void FixedUpdate()
        {
            rigid.velocity = Direction * Speed;
        }
        protected override void BackToGun()
        {
            elapsedTime = 0;
            base.BackToGun();
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
                ApplyBurnEffect(burnEffect, other.GetComponentInParent<PlayerHealth>());
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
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