using System.Collections;
using MetroidDX.Game;
using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Enemies
{
    public class BossHealth : Health<float>
    {
        [SerializeField] SpriteRenderer[] sprites;
        [SerializeField] HealthConfig healthConfig;
        [SerializeField] MetroidDX.Enemies.Boss boss;
        [SerializeField] UnityEvent OnDamage;

        [System.Serializable]
        public struct HealthConfig
        {
            public Color mediumHigh;
            public Color medium;
            public Color low;
        }
        public Color currentHealthColor { get; private set; }
        public bool onInvulnerable { get; set; }

        private void Awake()
        {
            rb2d = GetComponentInParent<Rigidbody2D>();
            maxHealth = health;
            currentHealthColor = Color.white;
        }
        public override void Take(float damage)
        {
            if (!onInvulnerable)
            {
                OnDamage?.Invoke();
                health -= damage;
                StartCoroutine(VisualFeedBack());
                if (health <= 0 && enabled)
                {
                    StartCoroutine(nameof(Dissolve));
                    enabled = false;
                }
            }
        }
        private IEnumerator VisualFeedBack()
        {
            CheckHealthState();

            foreach (SpriteRenderer element in sprites)
                element.color = Color.red;

            yield return new WaitForSecondsRealtime(0.1f);

            foreach (SpriteRenderer element in sprites)
                element.color = currentHealthColor;
        }
        private void CheckHealthState()
        {
            if (health <= maxHealth * .25f && health > 0)
                SetHealthColor(healthConfig.low);
            else if (health <= maxHealth * .5f && health > maxHealth * .25f)
                SetHealthColor(healthConfig.medium);
            else if (health <= maxHealth * .75f && health > .5f)
                SetHealthColor(healthConfig.mediumHigh);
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
            currentHealthColor = color;
        }
        IEnumerator Dissolve()
        {
            float fade = 1;
            float elapsedTime = 0;
            while (fade <= 1)
            {
                fade = Mathf.Lerp(0, 1, elapsedTime / 1);
                elapsedTime += Time.deltaTime;
                foreach (SpriteRenderer sprite in sprites)
                    sprite.material.SetFloat("_Fade", fade);
                yield return null;
            }
            OnDeath();
        }


        public override void SetDide(float side)
        {
        }
    }
}
