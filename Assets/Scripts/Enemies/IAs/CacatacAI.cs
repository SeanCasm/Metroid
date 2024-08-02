using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class CacatacAI : EnemyGrounded
    {
        [SerializeField] float cooldownTime = 2.5f;
        [SerializeField] int projectiles = 5;
        [SerializeField] Pool bulletPool;
        private bool canAttack = true;
        new void Awake()
        {
            base.Awake();
            bulletPool = GetComponent<Pool>();
        }
        private new void OnEnable()
        {
            base.OnEnable();
            pDetect.OnDetection += PlayerDetected;
            pDetect.OnOut += Walk;
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= PlayerDetected;
            pDetect.OnOut -= Walk;
        }
        private void Cooldown()
        {
            canAttack = true;
        }
        private void Update()
        {
            UpdateCheck();
            if (wallInFront)
                Animation_Flip();
        }
        protected override void FlipEnd()
        {
            CurrentSpeed = speed;
            base.FlipEnd();
        }
        private void FixedUpdate()
        {
            base.OnFixedUpdate();
        }
        private void Move()
        {
            if (pDetect.IsDetected)
            {
                canAttack = true;
                PlayerDetected();
            }
            else
            {
                CurrentSpeed = speed;
            }
        }
        void Walk()
        {
            CurrentSpeed = speed;
            canAttack = true;
        }
        private void PlayerDetected()
        {
            if (canAttack)
            {
                base.SetVelocity(Vector2.zero);
                CurrentSpeed = 0;
                Anim.SetTrigger("Attack");
                Invoke(nameof(Cooldown), cooldownTime);
                canAttack = false;
            }
        }
        public void Shoot()
        {
            base.PlayAttackClip();
            int currentAngle = 0;

            for (int i = 0; i < projectiles; i++)
            {
                Vector2 direction = Quaternion.Euler(0, 0, currentAngle) * transform.right;
                bulletPool.EnableNextPoolObject(direction);
                currentAngle += 45;
            }
        }
    }
}
