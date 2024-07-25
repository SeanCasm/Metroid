using UnityEngine;
namespace MetroidDX.Enemies
{
    public class EnemyBase : MonoBehaviour, ISlowable, IVisibleObject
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
        protected PlayerDetector pDetect;
        public bool IsVisible { get; set; }
        protected bool IsUsingAnimator { get; private set; }
        protected float CurrentSpeed { get; set; }
        protected bool IsMoving => CurrentSpeed != 0;

        public float CurrentGravityForce { get; set; } = 1;
        public int EnemyBodiesOver { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

        protected float movementSlow = 1;
        private AudioSource audioSource;
        protected virtual void Awake()
        {
            if (detectPlayer) pDetect = GetComponentInChildren<PlayerDetector>();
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
                movementSlow += newSlow.MovementSlow;
                if (movementSlow > 1 && IsUsingAnimator)
                    Anim.speed = .65f;

                CurrentGravityForce = newSlow.NewGravityForce;
            }
        }
        protected void SetVelocity(Vector2 newSpeed)
        {
            Rigid.gravityScale = CurrentGravityForce;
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
        public void RevokeSlow(SlowData slow)
        {
            if (waterSlowAffected && slow.IsLiquidSlowType)
            {
                movementSlow -= slow.MovementSlow;

                CurrentGravityForce = 1;
                if (movementSlow <= 1)
                {
                    if (IsUsingAnimator)
                        Anim.speed = 1;
                    movementSlow = 1;
                }
            }
        }
    }
}