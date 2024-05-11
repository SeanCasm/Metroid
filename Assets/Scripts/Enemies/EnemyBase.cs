using UnityEngine;
namespace MetroidDX.Enemies
{
    public class EnemyBase : MonoBehaviour, ISlowable
    {
        [Header("Enemy behaviour")]
        [SerializeField] protected bool waterSlowAffected = true;
        [SerializeField] protected bool detectPlayer;
        [Header("Enemy settings")]
        [SerializeField] protected float speed;
        [Header("Sound effects")]
        [SerializeField] protected AudioClip attack;
        public Animator Anim { get; set; }
        public Rigidbody2D Rigid { get; set; }
        protected EnemyHealth enemyHealth;
        protected PlayerDetector pDetect;
        protected bool isVisible;
        protected bool IsUsingAnimator { get; private set; }
        protected float CurrentSpeed { get; set; }
        protected bool IsMoving => CurrentSpeed != 0;

        public float CurrentGravityForce { get; set; } = 1;

        protected float slow = 1;
        private AudioSource audioSource;
        protected void Awake()
        {
            if (detectPlayer) pDetect = GetComponentInChildren<PlayerDetector>();
            ConfigAudioListener();
            ConfigAnimator();
            enemyHealth = GetComponentInChildren<EnemyHealth>();
            Rigid = GetComponent<Rigidbody2D>();
            CurrentSpeed = speed;
        }
        protected void OnEnable()
        {

        }
        protected void OnBecameVisible()
        {
            isVisible = true;
            if (IsUsingAnimator)
                Anim.speed = slow;
        }
        protected void OnBecameInvisible()
        {
            isVisible = false;
            if (IsUsingAnimator)
                Anim.speed = 0;
        }
        void ConfigAnimator()
        {
            IsUsingAnimator = TryGetComponent(out Animator tempAnim);
            Anim = IsUsingAnimator ? tempAnim : null;
        }
        void ConfigAudioListener()
        {
            if (attack != null && audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
                audioSource.loop = false;
                audioSource.playOnAwake = false;
            }
        }
        public void ApplySlow(float newSlow)
        {
            if (waterSlowAffected)
            {
                if (IsUsingAnimator)
                    Anim.speed = newSlow;
                slow = newSlow;
                CurrentGravityForce = newSlow / 2;
            }
        }
        protected void SetVelocity(Vector2 newSpeed)
        {
            Rigid.gravityScale = CurrentGravityForce;
            Rigid.velocity = newSpeed;
        }
        protected void PlayAttackClip()
        {
            if (audioSource != null && attack != null)
            {
                audioSource.clip = attack;
                audioSource.Play();
            }
        }
        public void RevokeSlow()
        {
            if (waterSlowAffected)
            {
                if (IsUsingAnimator)
                    Anim.speed = 1;
                CurrentGravityForce = slow = 1;
            }
        }
    }
}