using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class CacatacAI : EnemyGrounded
    {
        [SerializeField] float cooldownTime = 2.5f;
        [SerializeField] int projectils = 5;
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
            Weapon[] bulletComponent = new Weapon[projectils];
            int angle = 0;
            for (int i = 0; i < projectils; i++)
            {
                var bullet = bulletPool.EnableNextPoolObject();
                bulletComponent[i] = bullet.GetComponent<Weapon>();
                bulletComponent[i].transform.eulerAngles = new Vector3(0, 0, angle);
                bulletComponent[i].Direction = bulletComponent[i].transform.right;
                angle += 45 * upsideDown;
            }

        }
    }
}
