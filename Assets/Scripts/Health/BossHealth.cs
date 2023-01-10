using System;
using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.Enemy.Utils;
using UnityEngine;
namespace MetroidDX.Game.Health
{
    public class BossHealth : Health<float>, IDamageable<float>, IInvulnerable
    {
        [SerializeField] bool invMissiles, invSuperMissiles, invBeams, invBombs, invSuperBombs, invFreeze, invPlasma, invSpazer;
        [SerializeField] SpriteRenderer[] sprites;
        [SerializeField] HealthConfig healthConfig;
        [SerializeField] MetroidDX.Enemy.Boss boss;

        [System.Serializable]
        public struct HealthConfig
        {
            public Color quarterHealth;
            public Color halfHealth;
            public Color lowHealth;
        }
        public Color currentHealthColor { get; private set; }
        private HealthTier healthTier = HealthTier.Full;
        public Action OnDamage;
        public bool Damaged { get; set; }
        public bool onInvulnerable { get; set; }
        public bool InvPlasma => invPlasma;
        private float totalHealth;
        public float TotalHealth { get => totalHealth; }

        public bool InvMissiles => invMissiles; public bool InvSuperMissiles => invSuperMissiles;

        public bool InvBeams => invBeams; public bool InvBombs => invBombs;

        public bool InvSuperBombs => invSuperBombs; public bool InvFreeze => invFreeze;
        public bool InvSpazer => invSpazer;

        private void Awake()
        {
            rb2d = GetComponentInParent<Rigidbody2D>();
            totalHealth = health;
            currentHealthColor = Color.white;
        }
        public void Take(float damage)
        {
            if (!onInvulnerable)
            {
                OnDamage?.Invoke();
                StartCoroutine(VisualFeedBack());
                health -= damage;
                CheckHealthState();
                Damaged = true;
                if (healthTier == HealthTier.High)
                {
                    SetHealthColor(healthConfig.quarterHealth);
                    currentHealthColor = healthConfig.quarterHealth;
                }
                else
                if (healthTier == HealthTier.Half)
                {
                    SetHealthColor(healthConfig.halfHealth);
                    currentHealthColor = healthConfig.halfHealth;
                }
                else
                if (healthTier == HealthTier.Low)
                {
                    SetHealthColor(healthConfig.lowHealth);
                    currentHealthColor = healthConfig.lowHealth;
                }
                if (health <= 0 && enabled)
                {
                    StartCoroutine(nameof(Dissolve));
                    enabled = false;
                }
            }
        }
        private IEnumerator VisualFeedBack()
        {
            foreach (SpriteRenderer element in sprites)
                element.color = Color.red;

            yield return new WaitForSecondsRealtime(0.1f);

            foreach (SpriteRenderer element in sprites)
                element.color = currentHealthColor;
        }
        private void CheckHealthState()
        {
            if (health >= maxHealth * .75f && health <= maxHealth && healthTier == HealthTier.Full)
                healthTier = HealthTier.High;
            else if (health <= maxHealth * .5f && health > maxHealth * .25f && healthTier == HealthTier.High)
                healthTier = HealthTier.Half;
            else if (health <= maxHealth * .25f && health > 0 && healthTier == HealthTier.Half)
                healthTier = HealthTier.Low;
        }
        private void OnDeath()
        {
            boss.OnDeath();
            Instantiate(DropManager.instance.reloadAll, transform.position, Quaternion.identity, null);
            Destroy(gameObject.GetParent());
        }
        public void SetHealthColor(Color color)
        {
            foreach (SpriteRenderer element in sprites)
                element.color = color;
        }
        IEnumerator Dissolve()
        {
            float fade = 1;
            while (fade > 0)
            {
                float localFade = fade -= Time.deltaTime;
                foreach (SpriteRenderer sprite in sprites)
                    sprite.material.SetFloat("_Fade", localFade);
                yield return null;
            }
            OnDeath();
        }
        public void SetDide(float side)
        {
        }

    }
}
public enum HealthTier
{
    Full, High, Half, Low, Dead
}
