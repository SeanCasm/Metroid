using System.Collections;
using MetroidDX.Game;
using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Enemies
{
    public class BossHealth : Health
    {
        [SerializeField] SpriteRenderer[] sprites;
        [SerializeField] Transform dropReference;
        [SerializeField] UnityEvent OnDamage;
        [SerializeField] AudioClip damageClip;
        bool isDead;
        private void Awake()
        {
            rb2d = GetComponentInParent<Rigidbody2D>();
            audioSource = GetComponentInParent<AudioSource>();
            maxHealth = health;
        }
        public override void Take(int damage)
        {
            if (!isDead)
            {
                OnDamage?.Invoke();
                health -= damage;
                if (!audioSource.isPlaying)
                {
                    audioSource.clip = damageClip;
                    audioSource.Play();
                }
                StartCoroutine(nameof(VisualFeedBack));
                if (health <= 0)
                {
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
            OnDeathLate.Invoke();
            BossBattleDrop.current.DropABunch(dropReference);
            Destroy(gameObject.GetParent());
        }
        IEnumerator Dissolve()
        {
            OnDeath?.Invoke();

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


        public override void OnSideDamage(float side)
        {
        }
    }
}
