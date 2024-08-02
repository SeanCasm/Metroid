using MetroidDX.Game.Scenario;
using UnityEngine;

namespace MetroidDX.Player.Weapon
{
    public class Bomb : Weapon, IEnemyStunner
    {
        [SerializeField] protected AudioClip bombExplosion, bombset;
        [SerializeField] protected Animator animator;
        [SerializeField] protected AudioSource audioPlayer;
        #region Unity methods
        protected new void Start()
        {
            base.Start();
            animator = GetComponent<Animator>();
        }
        protected override void OnEnable()
        {
            base.OnEnable();
            if (!audioPlayer)
                audioPlayer = GetComponent<AudioSource>();

            audioPlayer.clip = bombset;

            audioPlayer.Play();
            Invoke(nameof(StartExplosion), 1);
        }
        protected override void OnTriggerEnter2D(Collider2D col)
        {
            bool isEnemy = col.CompareTag(Utilities.enemyTag);
            bool isCrumble = col.CompareTag(Utilities.crumbleTag);
            if (isEnemy)
                base.TryDamageEnemy(col);
            if (isCrumble)
                col.GetComponent<CrumbleBlock>().Break(beamType, FloorCollision, col.bounds.center);
        }
        #endregion
        protected virtual void StartExplosion()
        {
            animator.SetTrigger("Explode");
            collider.enabled = false;
        }
        protected override void BackToGun()
        {

        }
        #region Public methods
        protected virtual void Explode()
        {
            collider.enabled = true;
            audioPlayer.clip = bombExplosion;
            audioPlayer.Play();
        }
        private void ExplosionCompleted()
        {
            animator.Rebind();
            base.BackToGun();
        }
        public virtual int Stun()
        {
            return 1;
        }
        #endregion
    }
}

