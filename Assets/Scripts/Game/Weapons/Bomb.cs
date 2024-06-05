using UnityEngine;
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
                if (col.TryGetComponent<EnemyHealth>(out var health))
                    TryDoDamage(health);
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

