using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Enemies;

namespace MetroidDX.Player.Weapon
{
    public class PowerBomb : Bomb
    {
        #region Unity methods
        [SerializeField] float damageRate = .2f;
        private Collider2D coll2D;
        private List<EnemyHealth> enemies = new();
        public void MultiplyCurrentDamage(int multiplier) => Damage *= multiplier;
        new void Start()
        {
            base.Start();
            coll2D = GetComponent<Collider2D>();
        }
        new private void OnEnable()
        {
            if (!audioPlayer)
                audioPlayer = GetComponent<AudioSource>();

            audioPlayer.clip = bombset;

            audioPlayer.Play();
            Invoke(nameof(StartExplosion), 1);
        }
        new void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag(Utilities.enemyTag))
            {
                if (col.TryGetComponent<EnemyHealth>(out var health))
                    enemies.Add(health);
            }
        }
        #endregion
        protected override void BackToGun()
        {

        }
        private new void Explode()
        {
            animator.SetTrigger("Explode");
            audioPlayer.clip = bombExplosion;
            audioPlayer.Play();
            InvokeRepeating(nameof(RepeatingDamage), damageRate, damageRate);
        }
        #region Public methods
        public void Destroy()
        {
            Destroy(gameObject);
        }
        #endregion
        private void RepeatingDamage()
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                TryDoDamage(enemy, beamType);
            }
        }
        public int Stun()
        {
            return 3;
        }
    }
}