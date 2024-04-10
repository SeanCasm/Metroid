using System.Collections;
using MetroidDX.Game.Scenario;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class PKSHighTier : Boss
    {
        [SerializeField] Laser followerLaser;
        [SerializeField] float speed = 1;
        [SerializeField] Transform roomCenter;
        [SerializeField] AttackState attackState = AttackState.Follow;
        Rigidbody2D rigid;
        int shootingCount, currentShootingCount;
        float currentSpeed;
        bool shootInitialized;
        PlayerController player;
        GameObject laserParent;
        private void Start()
        {
            laserParent = followerLaser.transform.parent.gameObject;
            rigid = GetComponent<Rigidbody2D>();
            Init();
        }
        private void Update()
        {
            // Vector2 position = transform.position;
            switch (attackState)
            {
                case AttackState.Follow:
                    Laser();
                    break;
                case AttackState.Hide:
                    break;
            }

        }
        void Init()
        {
            shootingCount = Random.Range(4, 5);
            currentSpeed = speed;
            player = GameEssentials.current.playerController;
        }


        IEnumerator ChangeAttackState(float delay)
        {
            yield return new WaitForSeconds(delay);
            StartCoroutine(nameof(Reset));
            yield return new WaitUntil(() => currentShootingCount == 0);
            GenerateAttack();
        }
        IEnumerator Reset()
        {
            currentSpeed = speed;
            followerLaser.Interrupt();
            yield return new WaitUntil(() => !followerLaser.IsFiring);
            followerLaser.transform.eulerAngles = Vector2.zero;
            currentShootingCount = 0;
        }
        void GenerateAttack()
        {
            int enumLength = System.Enum.GetNames(typeof(AttackState)).Length;
            int randomIndex = Random.Range(0, enumLength);
            AttackState randomAttackState = (AttackState)randomIndex;
            attackState = randomAttackState;
        }
        private void Laser()
        {
            if (!laserParent.activeSelf)
                laserParent.SetActive(true);
            Vector2 playerPosition = player.TransformCenter + .16f * 3 * Vector3.up;
            rigid.position = Vector2.MoveTowards(transform.position, playerPosition, currentSpeed * Time.deltaTime);
            AimToPlayer();
        }
        void AimToPlayer()
        {
            if (followerLaser.IsFiring)
            {
                if (!shootInitialized)
                {
                    currentShootingCount++;
                    shootInitialized = true;
                    currentSpeed = 0;
                }
                return;
            }

            currentSpeed = speed;
            Vector2 laserDirection = (player.TransformCenter - followerLaser.CurrentPos).normalized;
            float rotationZ = Mathf.Atan2(laserDirection.y, laserDirection.x) * Mathf.Rad2Deg;
            followerLaser.Rotate(rotationZ);
            shootInitialized = false;
        }
        private enum AttackState
        {
            Follow, Hide
        }
    }
}