using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemy.IA
{

    public class PirateIA : EnemyGrounded
    {
        #region Properties
        [SerializeField] Pool bulletsPool;
        [SerializeField] float minAltitude;
        private bool idleShooting, isIdle;
        private int[] idleTime = new int[10];
        #endregion
        #region Unity Methods
        protected new void Awake()
        {
            base.Awake();
            for (int i = 0; i < idleTime.Length; i++)
            {
                idleTime[i] = Random.Range(4, 7);
            }
            currentSpeed = speed;
            enemyHealth = GetComponentInChildren<EnemyHealth>();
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
            if (Time.deltaTime > 0)
            {
                UpdateCheck();
                if (pDetect.detected && isGrounded)
                {
                    if (pDetect.GetPlayerTransformCenter().x < transform.position.x && facingRight)
                        Flip();
                    else if (pDetect.GetPlayerTransformCenter().x > transform.position.x && !facingRight)
                        Flip();
                    if (!idleShooting)
                    {
                        if (pDetect.GetPlayerTransformCenter().y >= transform.position.y + minAltitude)
                            anim.SetTrigger("Shoot D up");

                        else if (pDetect.GetPlayerTransformCenter().y < transform.position.y - minAltitude)
                            anim.SetTrigger("Shoot D down");

                        else anim.SetTrigger("Shoot");

                        idleShooting = true;
                        Invoke("StartCheck", 2f);
                    }
                }
                else if (!pDetect.detected)
                {
                    if (!IsInvoking(nameof(SetIdleState)))
                        Invoke(nameof(SetIdleState), idleTime[Random.Range(0, idleTime.Length)]);
                    currentSpeed = speed;
                }
            }
        }
        protected void LateUpdate() => anim.SetBool("Idle", pDetect.detected || isIdle);
        protected void FixedUpdate()
        {
            if (pDetect.detected || (isIdle && !pDetect.detected && !idleShooting))
                currentSpeed = 0;
            else if (!pDetect.detected && !idleShooting)
            {
                Vector3 speed = pDetect.detected ? velocity * 2f : velocity;
                rigid.velocity = speed;
            }
        }

        #endregion
        protected void SetIdleState()
        {
            isIdle = !true;
        }
        protected void OnDamage(float side)
        {
            if (pDetect.detected)
                return;

            if (side < transform.position.x && facingRight)
                Flip();
            else if (side > transform.position.x && !facingRight)
                Flip();
        }

        protected void StartCheck() => idleShooting = false;
        public void ShootEvent()
        {
            foreach (Transform element in bulletsPool.ShootPoint)
                bulletsPool.ActiveNextPoolObject();
        }
    }
}