using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Game.UI;
using MetroidDX.Enemies;

namespace MetroidDX.Player.Weapon
{
    public class Bomb : Weapon, IEnemyStunner
    {
        [SerializeField] protected AudioClip bombExplosion, bomset;
        [SerializeField] protected float timeToExplode;
        protected Animator animator;
        protected AudioSource audioPlayer;
        protected System.Action OnExplosion;
        #region Unity methods
        protected new void OnEnable()
        {
            OverHeatBar.onFire.Invoke(hotPoints);
            Invoke(nameof(Explode), timeToExplode);
            transform.SetParent(null);
            audioPlayer = GetComponent<AudioSource>();

            audioPlayer.Play();
        }
        protected new void Start()
        {
            animator = GetComponent<Animator>();
        }
        protected void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag(Utilities.enemyTag))
            {
                EnemyHealth health = col.GetComponent<EnemyHealth>();
                if (health != null)
                    TryDoDamage(damage, health, beamType);
            }
        }
        #endregion
        private void Explode() => animator.SetTrigger("Explode");
        #region Public methods
        public void PlayExplosion()
        {
            audioPlayer.clip = bombExplosion;
            audioPlayer.Play();
        }
        private void Destroy()
        {
            OnExplosion?.Invoke();
            transform.SetParent(parent);
            animator.Rebind();
            transform.position = parent.position;
            gameObject.SetActive(false);
            audioPlayer.clip = bomset;
        }

        public virtual int Stun()
        {
            return 1;
        }

        public void SetPooleable(bool pooleable)
        {

        }

        #endregion
    }
}

