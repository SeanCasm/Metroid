using UnityEngine;
namespace MetroidDX.Enemies
{
    public class EnemyBase<T> : MonoBehaviour, ISlowable, IVisibleObject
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
        protected EnemyHealth myHealth;
        protected T pDetect;
        public bool IsVisible { get; set; }
        protected bool IsUsingAnimator { get; private set; }
        protected float CurrentSpeed { get; set; }
        protected bool IsMoving => CurrentSpeed != 0;
        public float FallingSpeedLimiter { get; set; } = 1;

        protected float movementSlow = 1;
        protected AudioSource audioSource;
        protected virtual void Awake()
        {
            if (detectPlayer) pDetect = GetComponentInChildren<T>();
            ConfigAudioListener();
            ConfigAnimator();
            myHealth = GetComponentInChildren<EnemyHealth>();
            Rigid = GetComponent<Rigidbody2D>();
            CurrentSpeed = speed;
        }
        protected void OnEnable()
        {

        }
        protected void OnBecameVisible()
        {
            IsVisible = true;
            if (IsUsingAnimator)
                Anim.speed = movementSlow;
        }
        protected void OnBecameInvisible()
        {
            IsVisible = false;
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
        public void ApplySlow(SlowData newSlow)
        {
            if (waterSlowAffected && newSlow.IsLiquidSlowType)
            {
                movementSlow = .5f;
                if (movementSlow <= .3f)
                    movementSlow = .3f;
                FallingSpeedLimiter = -1f;
            }
        }
        public void RevokeSlow(SlowData slow)
        {
            if (waterSlowAffected && slow.IsLiquidSlowType)
            {
                FallingSpeedLimiter = movementSlow = 1;
                if (IsUsingAnimator)
                    Anim.speed = 1;
            }
        }
        protected void SetVelocity(Vector2 newSpeed)
        {
            if (newSpeed.y <= -2f && FallingSpeedLimiter < 0)
                newSpeed.y = FallingSpeedLimiter;
            Rigid.velocity = newSpeed;
        }
        protected void PlayAttackClip()
        {
            if (audioSource != null && attack != null && IsVisible)
            {
                audioSource.clip = attack;
                audioSource.Play();
            }
        }
        protected virtual void OnDeath()
        {

        }
    }
}