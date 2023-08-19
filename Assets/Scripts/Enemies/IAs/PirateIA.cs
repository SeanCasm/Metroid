using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.IA
{

    public class PirateIA : EnemyGrounded
    {
        #region Properties
        [SerializeField] protected Pool bulletsPool;
        [SerializeField] protected float minAltitude;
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
            if (pDetect.detected && !isAttacking && Time.timeScale > 0)
            {
                PlayerPositionCheck();
                AttackCheck();
            }
            else if (!pDetect.detected && !isAttacking && Time.timeScale > 0)
                currentSpeed = speed;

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
                    anim.SetTrigger("Shoot D up");

                else if (pDetect.GetPlayerTransformCenter().y < transform.position.y - minAltitude)
                    anim.SetTrigger("Shoot D down");

                else anim.SetTrigger("Shoot");

                currentSpeed = 0;
                isAttacking = true;
            }
        }
        private void PlayerPositionCheck()
        {
            float playerX = pDetect.GetPlayerTransformCenter().x;
            float selfX = transform.position.x;
            if (playerX < selfX && facingRight)
                Flip();
            else if (playerX > selfX && !facingRight)
                Flip();
        }
        protected void LateUpdate() => anim.SetBool("Idle", pDetect.detected || isAttacking);
        protected void FixedUpdate()
        {
            base.OnFixedUpdate();
            rigid.velocity = velocity;
        }

        #endregion
        protected void OnDamage(float side)
        {
            if (pDetect.detected)
                return;

            if (side < transform.position.x && facingRight)
                Flip();
            else if (side > transform.position.x && !facingRight)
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