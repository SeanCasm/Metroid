using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{

    public class PirateIA : EnemyGrounded
    {
        #region Properties
        [SerializeField] protected Pool bulletsPool;
        [SerializeField] protected float minAltitude;
        [Header("Pirate behaviour config")]
        [SerializeField] bool isSentinel;
        [SerializeField] float attackCooldown = 1;
        [SerializeField] bool toCrouchDown;
        private bool isAttacking;
        #endregion
        #region Unity Methods
        protected new void Awake()
        {
            base.Awake();
        }
        protected new void OnEnable()
        {
            base.OnEnable();
            enemyHealth.OnSideDamage += OnDamage;
        }
        protected void OnDisable()
        {
            enemyHealth.OnSideDamage -= OnDamage;
        }
        protected void Update()
        {
            UpdateCheck();
            if (isSentinel)
                CurrentSpeed = 0;
            if (pDetect.IsDetected && !isAttacking && Time.timeScale > 0)
            {
                PlayerPositionCheck();
                AttackCheck();
            }
            else if (!pDetect.IsDetected && !isAttacking && Time.timeScale > 0 && !isSentinel)
                CurrentSpeed = speed;

        }
        private void Anim_StopAttack()
        {
            isAttacking = false;
        }
        private void AttackCheck()
        {
            if (!isAttacking)
            {
                if (pDetect.GetPlayerTransformCenter().y >= transform.position.y + minAltitude)
                    Anim.SetTrigger("Shoot D up");

                else if (pDetect.GetPlayerTransformCenter().y < transform.position.y - minAltitude)
                    Anim.SetTrigger("Shoot D down");

                else Anim.SetTrigger("Shoot");

                CurrentSpeed = 0;
                isAttacking = true;
            }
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
            Anim.SetBool("Idle", !pDetect.IsDetected && !isAttacking && CurrentSpeed == 0);
            Anim.SetBool("Crouch", toCrouchDown && !isAttacking && CurrentSpeed == 0);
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
                bulletsPool.ActiveNextPoolObject();
        }
    }
}