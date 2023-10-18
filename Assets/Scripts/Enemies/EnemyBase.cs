using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies
{
    [RequireComponent(typeof(AudioSource))]
    public class EnemyBase : MonoBehaviour, ISlowable
    {
        [Header("Enemy behaviour")]
        [SerializeField] protected bool waterSlowAffected = true;
        [SerializeField] protected bool detectPlayer;
        [Header("Enemy settings")]
        [SerializeField] protected float speed;
        [Header("Sound effects")]
        [SerializeField] protected AudioClip attack;
        [SerializeField] bool useAnimator = true;
        public Animator anim { get; set; }
        public Rigidbody2D rigid { get; set; }
        protected EnemyHealth enemyHealth;
        protected PlayerDetector pDetect;
        protected bool isVisible;
        protected float currentSpeed { get; set; }

        protected float slow = 1;
        private AudioSource audioSource;
        protected void Awake()
        {
            if (detectPlayer) pDetect = GetComponentInChildren<PlayerDetector>();
            audioSource = GetComponent<AudioSource>();
            if (useAnimator)
                anim = GetComponent<Animator>();
            enemyHealth = GetComponentInChildren<EnemyHealth>();
            rigid = GetComponent<Rigidbody2D>();
            currentSpeed = speed;
        }
        protected void OnEnable()
        {

        }
        protected void OnBecameVisible()
        {
            isVisible = true;
            if (useAnimator)
                anim.speed = slow;
        }
        protected void OnBecameInvisible()
        {
            isVisible = false;
            if (useAnimator)
                anim.speed = 0;
        }

        public void ApplySlow(float newSlow)
        {
            if (waterSlowAffected)
            {
                if (useAnimator)
                    anim.speed = newSlow;
                slow = newSlow;
            }
        }
        protected void SetVelocity(Vector2 newSpeed)
        {
            rigid.velocity = newSpeed;
        }
        protected void PlayAttackClip()
        {
            audioSource.clip = attack;
            audioSource.Play();
        }
        public void RevokeSlow()
        {
            if (waterSlowAffected)
            {
                if (useAnimator)
                    anim.speed = 1;
                slow = 1;
            }
        }
    }
}