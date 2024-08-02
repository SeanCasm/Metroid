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
        [SerializeField] float attackCooldown = 1;
        Vector2 playerDirection;
        protected bool isAttacking, isCooldownActivated;
        float elapsedPatrollingTime, elapsedJumpTime;
        int idleTime;
        #endregion
        #region Unity Methods
        protected new void Awake()
        {
            base.Awake();
        }
        protected new void OnEnable()
        {
            base.OnEnable();
            idleTime = Random.Range(3, 6);
            myHealth.OnSideDamage += OnDamage;
            pDetect.OnDetection += Attack;
        }
        protected void OnDisable()
        {
            myHealth.OnSideDamage -= OnDamage;
            pDetect.OnDetection -= Attack;
        }
        protected void Update()
        {
            if (!isAttacking && IsMoving)
            {
                elapsedPatrollingTime += Time.deltaTime;
                if (elapsedPatrollingTime >= idleTime)
                    Warning();
            }
            UpdateCheck();
        }
        private void Anim_StopAttack()
        {
            isAttacking = false;
            isCooldownActivated = true;
            Invoke(nameof(Cooldown), attackCooldown);
        }
        void Cooldown()
        {
            isCooldownActivated = false;
            if (pDetect.IsDetected)
                Attack();
            else
                Move();
        }
        void Warning()
        {
            CurrentSpeed = 0;
            idleTime = Random.Range(3, 6);
            Invoke(nameof(Move), 3);
        }
        protected void Attack()
        {
            if (!isAttacking && !isCooldownActivated)
            {
                CurrentSpeed = 0;
                CancelInvoke(nameof(Move));
                isAttacking = true;
                bool isRotating = PlayerPositionCheck();
                if (!isRotating)
                    AttackCheck();
            }
        }
        protected virtual void StopJump()
        {
            elapsedJumpTime = 0;
        }
        void Move()
        {
            CurrentSpeed = speed;
            elapsedPatrollingTime = 0;
        }
        private void AttackCheck()
        {
            Vector3 player = pDetect.GetPlayerTransformCenter();
            if (player.y >= centerReference.position.y + minAltitude)
                Anim.SetTrigger("Shoot D up");

            else if (player.y < centerReference.position.y - minAltitude)
                Anim.SetTrigger("Shoot D down");

            else Anim.SetTrigger("Shoot");

            playerDirection = pDetect.PlayerDirection(centerReference.position);
        }
        private bool PlayerPositionCheck()
        {
            float playerX = pDetect.GetPlayerTransformCenter().x;
            float selfX = transform.position.x;
            if (playerX < selfX && IsFacingRight)
            {
                FlipStart();
                return true;
            }
            else if (playerX > selfX && !IsFacingRight)
            {
                FlipStart();
                return true;
            }

            return false;
        }
        protected override void FlipEnd()
        {
            base.FlipEnd();
            if (pDetect.IsDetected)
            {
                isAttacking = false;
                Attack();
            }
            else
                Move();
        }
        protected void LateUpdate()
        {
            Anim.SetBool("Attack", isAttacking && !isChangingDirection);
            Anim.SetBool("Idle", (!pDetect.IsDetected && !isAttacking && !IsMoving && !isChangingDirection) || isCooldownActivated);
            Anim.SetBool("Flip", isChangingDirection);
        }
        protected void FixedUpdate()
        {
            base.OnFixedUpdate();
        }

        #endregion
        protected void OnDamage(float side)
        {
            if (isChangingDirection || isAttacking)
                return;
            if (side < transform.position.x && IsFacingRight)
                FlipStart();
            else if (side > transform.position.x && !IsFacingRight)
                FlipStart();
        }

        public void ShootEvent()
        {
            base.PlayAttackClip();
            bulletsPool.EnableShootpointsNextPoolObject(playerDirection);
        }
    }
}