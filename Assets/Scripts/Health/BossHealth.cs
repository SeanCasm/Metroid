using System.Collections;
using MetroidDX.Game;
using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Enemies
{
    public class BossHealth : Health<float>
    {
        [SerializeField] SpriteRenderer[] sprites;
        [SerializeField] MetroidDX.Enemies.Boss boss;
        [SerializeField] Transform dropReference;
        [SerializeField] UnityEvent OnDamage;
        public bool onInvulnerable { get; set; }
        bool isDead;
        private void Awake()
        {
            rb2d = GetComponentInParent<Rigidbody2D>();
            maxHealth = health;
        }
        public override void Take(float damage)
        {
            if (!onInvulnerable && !isDead)
            {
                OnDamage?.Invoke();
                health -= damage;
                StartCoroutine(nameof(VisualFeedBack));
                if (health <= 0)
                {
                    OnDeath?.Invoke();
                    StopCoroutine(nameof(VisualFeedBack));
                    isDead = true;
                    StartCoroutine(nameof(Dissolve));
                }
            }
        }
        private IEnumerator VisualFeedBack()
        {
            foreach (SpriteRenderer element in sprites)
                element.color = Color.red;

            yield return new WaitForSecondsRealtime(0.1f);

            foreach (SpriteRenderer element in sprites)
                element.color = Color.white;
        }
        private void OnLateDeath()
        {
            BossBattleDrop.current.DropABunch(dropReference);
            Destroy(gameObject.GetParent());
        }
        IEnumerator Dissolve()
        {
            float fade = 1;
            float elapsedTime = 0;
            float time = 3;
            while (elapsedTime <= time)
            {
                fade = Mathf.Lerp(1, 0, elapsedTime / time);
                elapsedTime += Time.deltaTime;
                foreach (SpriteRenderer sprite in sprites)
                    sprite.material.SetFloat("_Fade", fade);
                yield return null;
            }
            OnLateDeath();
        }


        public override void SetDide(float side)
        {
        }
    }
}
