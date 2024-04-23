using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{

    public class PirateIA : EnemyGrounded
    {
        #region Properties
        [SerializeField] protected float minAltitude;
        [SerializeField] protected Pool bulletsPool;
        [SerializeField] Transform centerReference;
        [Header("Pirate behaviour config")]
        [SerializeField] bool isWard;
        [SerializeField] float attackCooldown = 1;
        [SerializeField] bool toCrouchDown;
        private bool isAttacking;
        float elapsedPatrollingTime;
        int[] idleTimers;
        int patrolIndex;
        #endregion
        #region Unity Methods
        protected new void Awake()
        {
            base.Awake();
            GeneratePatrolPause();
        }
        protected new void OnEnable()
        {
            base.OnEnable();
            enemyHealth.OnSideDamage += OnDamage;
            pDetect.OnDetection += Attack;
        }
        protected void OnDisable()
        {
            enemyHealth.OnSideDamage -= OnDamage;
            pDetect.OnDetection -= Attack;
        }
        protected void Update()
        {
            if (isWard)
                CurrentSpeed = 0;
            else
            {
                if (!isAttacking)
                {
                    elapsedPatrollingTime += Time.deltaTime;
                    if (elapsedPatrollingTime >= idleTimers[patrolIndex] && IsMoving)
                        Warning();
                }
                UpdateCheck();
            }
        }
        void ClampPatrolIndex()
        {
            if (patrolIndex >= idleTimers.Length)
                patrolIndex = 0;
        }
        void GeneratePatrolPause()
        {
            idleTimers = new int[2] { GenerateIdleTimes(), GenerateIdleTimes() };
        }
        int GenerateIdleTimes()
        {
            return Random.Range(3, 6);
        }
        private void Anim_StopAttack()
        {
            isAttacking = false;
            Invoke(nameof(Cooldown), attackCooldown);
        }
        void Cooldown()
        {
            if (pDetect.IsDetected)
                Attack();
            else if (!pDetect.IsDetected && !isWard)
                Move();
        }
        void Warning()
        {
            CurrentSpeed = 0;
            Invoke(nameof(MoveAfterIdlePatrol), 3);
        }
        void Attack()
        {
            if (!isAttacking)
            {
                PlayerPositionCheck();
                AttackCheck();
            }
        }
        void Move()
        {
            CurrentSpeed = speed;
            isAttacking = false;
            patrolIndex++;
            ClampPatrolIndex();
        }
        void MoveAfterIdlePatrol()
        {
            CurrentSpeed = speed;
            isAttacking = false;
            elapsedPatrollingTime = 0;
            patrolIndex++;
            ClampPatrolIndex();
        }
        private void AttackCheck()
        {
            Vector3 player = pDetect.GetPlayerTransformCenter();
            if (player.y >= centerReference.position.y + minAltitude)
                Anim.SetTrigger("Shoot D up");

            else if (player.y < centerReference.position.y - minAltitude)
                Anim.SetTrigger("Shoot D down");

            else Anim.SetTrigger("Shoot");

            CurrentSpeed = 0;
            isAttacking = true;
        }
        private void PlayerPositionCheck()
        {
            float playerX = pDetect.GetPlayerTransformCenter().x;
            float selfX = transform.position.x;
            if (playerX < selfX && IsFacingRight)
                Flip();
            else if (playerX > selfX && !IsFacingRight)
                Flip();
        }
        protected void LateUpdate()
        {
            Anim.SetBool("Attack", isAttacking);
            Anim.SetBool("Idle", !pDetect.IsDetected && !isAttacking && !IsMoving);
            // Anim.SetBool("Crouch", toCrouchDown && !isAttacking && !IsMoving);
        }
        protected void FixedUpdate()
        {
            base.OnFixedUpdate();
        }

        #endregion
        protected void OnDamage(float side)
        {
            if (pDetect.IsDetected)
                return;

            if (side < transform.position.x && IsFacingRight)
                Flip();
            else if (side > transform.position.x && !IsFacingRight)
                Flip();
        }

        public void ShootEvent()
        {
            base.PlayAttackClip();

            foreach (Transform element in bulletsPool.ShootPoint)
                bulletsPool.EnableNextPoolObject();
        }
    }
}