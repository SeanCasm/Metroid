using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class CacatarIA : EnemyGrounded
    {
        [SerializeField] float cooldownTime = 2.5f;
        [SerializeField] Pool bulletPool;
        private bool canAttack = true;
        private Transform shootPoint;
        private GameObject[] bulletArray = new GameObject[5];
        new void Awake()
        {
            base.Awake();
            bulletPool = GetComponent<Pool>();
            shootPoint = transform.GetChild(transform.childCount - 1);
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
            Weapon[] bulletComponent = new Weapon[5];

            for (int i = 0; i < 5; i++)
            {
                bulletArray[i] = bulletPool.ActiveNextPoolObject();
                bulletComponent[i] = bulletArray[i].GetComponent<Weapon>();
            }
            int angle = 0;
            for (int i = 0; i < bulletComponent.Length; i++)
            {
                bulletComponent[i].direction = Quaternion.Euler(0, 0, angle) * Vector2.right;
                bulletComponent[i].transform.eulerAngles = new Vector3(0, 0, angle);
                angle += 45 * upsideDown;
            }
        }
    }
}
