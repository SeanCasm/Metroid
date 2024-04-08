using System.Collections;
using MetroidDX.Game.Scenario;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class PKSHighTier : Boss
    {
        [SerializeField] Transform lasersParent;
        [SerializeField] Laser followerLaser;
        [SerializeField] GameObject[] notFollowerLasers;
        [SerializeField] float speed = 1;
        [SerializeField] Transform roomCenter;
        [SerializeField] int angleUpdate = 4;
        [SerializeField] AttackState attackState = AttackState.LaserPlayer;
        Rigidbody2D rigid;
        int shootingCount, currentShootingCount;
        float currentSpeed;
        bool shootInitialized;
        Vector2 direction;
        Transform player;

        private void Start()
        {
            rigid = GetComponent<Rigidbody2D>();
            Init();
        }
        private void Update()
        {
            Vector2 position = transform.position;
            switch (attackState)
            {
                case AttackState.LaserPlayer:
                    Laser();
                    break;
                case AttackState.LaserStatic:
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
                case AttackState.LaserPlayer:
                    rigid.velocity = direction * currentSpeed;
                    break;
                case AttackState.LaserStatic:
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
        void Init()
        {
            shootingCount = Random.Range(4, 5);
            currentSpeed = speed;
            player = GameEssentials.current.playerController.transform;
        }

        void RotateLaserParent()
        {
            if (!notFollowerLasers[0].activeSelf)
            {
                EnableNotFollowerLasers(true);
                followerLaser.gameObject.SetActive(false);
                Invoke(nameof(ChangeAttackState), Random.Range(4, 6));
            }
            lasersParent.Rotate(new(0, 0, angleUpdate * Time.deltaTime));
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
            currentSpeed = speed;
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
            AimToPlayer();
        }
        void AimToPlayer()
        {
            if (!followerLaser.IsFiring)
            {
                currentSpeed = 0;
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
                currentSpeed = speed;
            }
        }
        void EnableNotFollowerLasers(bool enable)
        {
            foreach (var laser in notFollowerLasers)
                laser.SetActive(enable);
        }
        private enum AttackState
        {
            LaserPlayer, LaserStatic
        }
    }
}