using System.Collections;
using System.Collections.Generic;
using MetroidDX.Enemy.IA;
using MetroidDX.Game.Health;
using UnityEngine;

namespace MetroiDX.Enemy.Serris
{
    public class BodyPart : MonoBehaviour, IDamageable<float>, IInvulnerable, IFreezeUndamageable, IFreezeable
    {
        [SerializeField] float bodyHealth;
        [SerializeField] bool invMissiles, invSuperMissiles, invBeams, invBombs, invSuperBombs, invFreeze, invPlasma, invSpazer;
        [SerializeField] Material freeze;
        [SerializeField] HealthConfig healthConfig;

        [System.Serializable]
        public struct HealthConfig
        {
            public Color quarterHealth;
            public Color halfHealth;
            public Color lowHealth;
            public Color deadBody;
        }
        [SerializeField] SerrisIA serrisIA;
        public bool InvMissiles => invMissiles;
        public bool InvSuperMissiles => invSuperMissiles;
        public bool InvBeams => invBeams;
        public bool InvBombs => invBombs;
        public bool InvSuperBombs => invSuperBombs;
        public bool InvFreeze => invFreeze;
        public bool InvPlasma => invPlasma;
        public bool unFreezing { get; set; }
        public bool freezed { get; set; }
        private Material dissolve;
        public bool InvSpazer => invSpazer;
        private float maxHealth;
        private HealthTier healthTier = HealthTier.Full;
        private SpriteRenderer spriteRenderer;
        private Color currentColor;
        private void OnEnable()
        {
            serrisIA.OnRage += Unfreeze;
            serrisIA.OnRage += DefaultColor;
            serrisIA.OutRage += SetSpriteColor;
        }
        private void OnDisable()
        {
            serrisIA.OnRage -= Unfreeze;
            serrisIA.OnRage -= DefaultColor;
            serrisIA.OutRage -= SetSpriteColor;
        }
        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            dissolve = spriteRenderer.material;
            maxHealth = bodyHealth;
            currentColor = spriteRenderer.color;
        }
        private void SetSpriteColor()
        {
            spriteRenderer.color = currentColor;
        }
        public void Take(float damage)
        {
            if (bodyHealth > 0 && !serrisIA.invulnerable)
            {
                bodyHealth -= damage;
                CheckHealthState();
                serrisIA.DamageCount++;
                if (healthTier == HealthTier.High)
                {
                    spriteRenderer.color = healthConfig.quarterHealth;
                    currentColor = healthConfig.quarterHealth;
                }
                else if (healthTier == HealthTier.Half)
                {
                    spriteRenderer.color = healthConfig.halfHealth;
                    currentColor = healthConfig.halfHealth;
                }
                else if (healthTier == HealthTier.Low)
                {
                    spriteRenderer.color = healthConfig.lowHealth;
                    currentColor = healthConfig.lowHealth;
                }
            }
            if (bodyHealth <= 0)
            {
                enabled = false;
                StopAllCoroutines();
                spriteRenderer.material = dissolve;
                serrisIA.ApplyDeadBodyPart();
                invMissiles = invSuperMissiles = invBeams = invBombs = invFreeze = invPlasma
                = invSpazer = invSuperBombs = true;

                spriteRenderer.color = healthConfig.deadBody;
                currentColor = healthConfig.deadBody;
                GetComponent<CircleCollider2D>().enabled = false;
            }
        }
        private void CheckHealthState()
        {
            if (bodyHealth >= maxHealth * .75f && bodyHealth <= maxHealth && healthTier == HealthTier.Full)
                healthTier = HealthTier.High;
            else if (bodyHealth <= maxHealth * .5f && bodyHealth > maxHealth * .25f && healthTier == HealthTier.High)
                healthTier = HealthTier.Half;
            else if (bodyHealth <= maxHealth * .25f && bodyHealth > 0 && healthTier == HealthTier.Half)
                healthTier = HealthTier.Low;
        }
        public void FreezeMe()
        {
            if (!serrisIA.invulnerable && bodyHealth > 0)
            {
                invMissiles = invSuperMissiles = invSpazer = invBeams = invSuperBombs = invPlasma = false;
                CancelInvoke("Unfreeze");
                StopAllCoroutines();
                freezed = true;
                Invoke("Unfreeze", 4f);
                spriteRenderer.material = freeze;
                StartCoroutine(FreezeVisualFeedBack());
            }
        }

        public void Unfreeze()
        {
            spriteRenderer.material = dissolve;
            spriteRenderer.color = currentColor;
            freezed = false;
            invMissiles = invSuperMissiles = invSpazer = invBeams = invBombs = invSuperBombs = invPlasma = true;
        }
        private void DefaultColor()
        {
            StopAllCoroutines();
            spriteRenderer.color = spriteRenderer.color.Default();
        }
        public IEnumerator FreezeVisualFeedBack()
        {
            spriteRenderer.color = spriteRenderer.color.Default();
            yield return new WaitForSeconds(2f);
            while (freezed)
            {
                for (float i = 1; i >= 0.5f; i -= .5f)
                {
                    Color color = spriteRenderer.color;
                    spriteRenderer.color = color.SetColorRGB(i);
                    yield return new WaitForSeconds(0.05f);
                }
                for (float i = 0.5f; i <= 1; i += .5f)
                {
                    Color color = spriteRenderer.color;
                    spriteRenderer.color = color.SetColorRGB(i);
                    yield return new WaitForSeconds(0.05f);
                }
            }
            SetSpriteColor();
        }

        public void SetDide(float side)
        {
        }
    }

}

