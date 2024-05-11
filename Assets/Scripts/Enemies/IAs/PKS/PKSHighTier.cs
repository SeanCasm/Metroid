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
        [SerializeField] AttackState attackState = AttackState.Follow;
        Rigidbody2D rigid;
        float currentSpeed;
        bool shootInitialized;
        PlayerController player;
        GameObject laserParent;
        Animator animator;
        private void Start()
        {
            laserParent = followerLaser.transform.parent.gameObject;
            rigid = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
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
            currentSpeed = speed;
            player = GameEssentials.current.playerController;
        }
        IEnumerator Reset()
        {
            currentSpeed = speed;
            followerLaser.Interrupt();
            yield return new WaitUntil(() => !followerLaser.IsFiring);
            followerLaser.transform.eulerAngles = Vector2.zero;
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
                    shootInitialized = true;
                    currentSpeed = 0;
                    animator.SetBool("AttackLoop", true);
                }
                return;
            }
            else
            {
                animator.SetBool("AttackLoop", false);
            }

            currentSpeed = speed;
            Vector2 laserDirection = (player.TransformCenter - followerLaser.CurrentPos).normalized;
            float rotationZ = Mathf.Atan2(laserDirection.y, laserDirection.x) * Mathf.Rad2Deg;
            followerLaser.Rotate(rotationZ);
            shootInitialized = false;
        }
        public override void OnDeath()
        {
            attackState = AttackState.Death;
            if (followerLaser.IsFiring)
                followerLaser.Interrupt();
            animator.enabled = false;
            currentSpeed = 0;
            base.OnDeath();
        }
        private enum AttackState
        {
            Follow, Hide, Death
        }
    }
}