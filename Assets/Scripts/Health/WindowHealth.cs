using MetroidDX.Enemies;
using UnityEngine;
using UnityEngine.Events;

namespace MetroidDX.Player.Health
{
    [RequireComponent(typeof(AudioSource))]
    public class WindowHealth : EnemyDestroyableHealth
    {
        [SerializeField] Collider2D hitbox;
        [SerializeField] Sprite[] damageStatus;
        [SerializeField] UnityEvent OnFirstImpact;
        private void Start()
        {
            audioSource = GetComponent<AudioSource>();
            _renderer = GetComponent<SpriteRenderer>();
            maxHealth = 100;
        }
        public override void SetDide(float side)
        {
        }

        public override void Take(float damage)
        {
            if (health == maxHealth)
                OnFirstImpact?.Invoke();
            health -= damage;
            audioSource.Play();
            if (health <= 0)
            {
                hitbox.enabled = false;
                _renderer.enabled = false;
                onDeathRegister?.Invoke();
            }

            if (health <= maxHealth * 3 / 4 && health > maxHealth * 2 / 4)
            {
                _renderer.sprite = damageStatus[0];
            }
            else if (health <= maxHealth * 2 / 4 && health > maxHealth * 1 / 4)
            {
                _renderer.sprite = damageStatus[1];
            }
            else if (health <= maxHealth * 1 / 4)
            {
                _renderer.sprite = damageStatus[2];
            }
        }
    }
}