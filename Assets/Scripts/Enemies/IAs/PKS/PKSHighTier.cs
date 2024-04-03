using System.Collections;
using MetroidDX.Game.Scenario;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    [RequireComponent(typeof(Pool))]
    public class PKSHighTier : Boss
    {
        [SerializeField] Transform lasersParent;
        [SerializeField] Laser followerLaser;
        [SerializeField] GameObject[] notFollowerLasers;
        [SerializeField] LayerMask groundLayer;
        [SerializeField] float groundDistance = 0.08f, speed = 1;
        [SerializeField] Transform roomCenter;
        [SerializeField] int angleUpdate = 4;
        [SerializeField] AttackState attackState = AttackState.Laser;
        Rigidbody2D rigid;
        Pool pool;
        int shootingCount, currentShootingCount;
        float currentSpeed;
        bool shootInitialized;
        Vector2 direction;
        Transform player;

        private void Start()
        {
            rigid = GetComponent<Rigidbody2D>();
            pool = GetComponent<Pool>();
            Init();
        }
        private void Update()
        {
            Vector2 position = transform.position;
            switch (attackState)
            {
                case AttackState.Laser:
                    Laser();
                    break;
                case AttackState.Shooting:
                    if (currentSpeed != 0)
                        MoveToCenter(position);
                    else
                        Shoot();
                    break;
                case AttackState.LaserRotating:
                    if (currentSpeed != 0)
                        MoveToCenter(position);
                    else
                        RotateLaserParent();
                    break;
            }

        }
        private void FixedUpdate()
        {
            switch (attackState)
            {
                case AttackState.Laser:
                    rigid.velocity = direction * currentSpeed;
                    break;
                case AttackState.Shooting:
                    rigid.velocity = Vector2.zero;
                    break;
                case AttackState.LaserRotating:
                    rigid.velocity = Vector2.zero;
                    break;
            }
        }
        void MoveToCenter(Vector2 current)
        {
            rigid.position = Vector2.MoveTowards(current, roomCenter.position, currentSpeed * 2.5f * Time.deltaTime);
            float distance = Vector2.Distance(current, roomCenter.position);
            if (distance == 0f)
            {
                currentSpeed = 0;
            }
        }
        void Upwards()
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.up, groundDistance, groundLayer);
            if (hit.collider)
            {
                int yDirection = Random.Range(0, 2) == 0 ? 1 : -1;
                direction = new(0, yDirection);
                attackState = AttackState.Laser;
            }
        }
        void Init()
        {
            shootingCount = Random.Range(4, 5);
            currentSpeed = speed;
            player = GameEssentials.current.playerController.transform;

            int angle = 0;
            var bulletPool = pool.pool;
            for (int i = 0; i < pool.PoolSize; i++)
            {
                var weapon = bulletPool[i].GetComponent<Weapon>();
                weapon.direction = Quaternion.Euler(0, 0, angle) * Vector2.right;
                weapon.transform.eulerAngles = new Vector3(0, 0, angle);
                angle += 45;
            }
        }
        IEnumerator ShootBulletsFromPool()
        {
            while (currentShootingCount < shootingCount)
            {
                for (int i = 0; i < pool.PoolSize / 2; i++)
                    pool.ActiveNextPoolObject();
                yield return new WaitForSeconds(2);
                currentShootingCount++;
            }
            currentShootingCount = 0;
            ChangeAttackState();
        }

        void RotateLaserParent()
        {
            if (!notFollowerLasers[0].activeSelf)
            {
                EnableNotFollowerLasers(true);
                followerLaser.gameObject.SetActive(false);
            }
            lasersParent.Rotate(new(0, 0, angleUpdate * Time.deltaTime));
        }
        void Shoot()
        {
            if (!shootInitialized)
                StartCoroutine(nameof(ShootBulletsFromPool));
            shootInitialized = true;
        }
        void ChangeAttackState()
        {
            Reset();

            int enumLength = System.Enum.GetNames(typeof(AttackState)).Length;
            int randomIndex = Random.Range(0, enumLength);
            AttackState randomAttackState = (AttackState)randomIndex;
            attackState = randomAttackState;
        }
        void Reset()
        {
            EnableNotFollowerLasers(false);
            followerLaser.gameObject.SetActive(false);
            currentShootingCount = 0;
            lasersParent.eulerAngles = Vector2.zero;
            followerLaser.transform.eulerAngles = Vector2.zero;
        }
        private void Laser()
        {
            if (currentShootingCount >= shootingCount)
                ChangeAttackState();
            rigid.position = Vector2.MoveTowards(transform.position, player.position, currentSpeed * Time.deltaTime);
            if (!followerLaser.transform.parent.gameObject.activeSelf)
            {
                EnableNotFollowerLasers(false);
                followerLaser.transform.parent.gameObject.SetActive(true);
            }
            RotateIndividualLaser();
        }
        void RotateIndividualLaser()
        {
            if (!followerLaser.IsFiring)
            {
                Vector2 laserDirection = (player.position - followerLaser.CurrentPos).normalized;
                float rotationZ = Mathf.Atan2(laserDirection.y, laserDirection.x) * Mathf.Rad2Deg;
                followerLaser.Rotate(rotationZ);
                shootInitialized = false;
            }
            else
            {
                if (!shootInitialized)
                    currentShootingCount++;
                shootInitialized = true;
            }
        }
        void EnableNotFollowerLasers(bool enable)
        {
            foreach (var laser in notFollowerLasers)
                laser.SetActive(enable);
        }
        private enum AttackState
        {
            Laser, Shooting, LaserRotating
        }
    }
}