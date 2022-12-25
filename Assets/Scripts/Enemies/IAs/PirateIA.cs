using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
namespace MetroidDX.Enemy.IA
{

    public class PirateIA : EnemyBase
    {
        #region Properties
        [SerializeField] Pool bulletsPool;
        [SerializeField] float minAltitude;
        private float currentSpeed, horizontalVelocity;
        private GroundSlopeChecker efd;
        private bool idleShooting, isIdle;
        private int[] idleTime = new int[10];
        #endregion
        #region Unity Methods
        new void Awake()
        {
            base.Awake();
            for (int i = 0; i < idleTime.Length; i++)
            {
                idleTime[i] = Random.Range(4, 7);
            }
            currentSpeed = speed;
            enemyHealth = GetComponentInChildren<EnemyHealth>();
            efd = GetComponent<GroundSlopeChecker>();
        }
        private new void OnEnable()
        {
            base.OnEnable();
            enemyHealth.OnSideDamage += OnDamage;
        }
        private void OnDisable()
        {
            enemyHealth.OnSideDamage -= OnDamage;
        }
        void Update()
        {
            if (pDetect.detected && efd.onGround)
            {
                if (pDetect.GetPlayerTransformCenter().x < transform.position.x)
                {
                    if (efd.facingRight) { efd.Flip(); }
                }
                else if (pDetect.GetPlayerTransformCenter().x > transform.position.x)
                {
                    if (!efd.facingRight) { efd.Flip(); }
                }
                if (!idleShooting)
                {
                    if (pDetect.GetPlayerTransformCenter().y >= transform.position.y + minAltitude)
                    {
                        anim.SetTrigger("Shoot D up");
                    }
                    else if (pDetect.GetPlayerTransformCenter().y < transform.position.y - minAltitude)
                    {
                        anim.SetTrigger("Shoot D down");
                    }
                    else anim.SetTrigger("Shoot");

                    idleShooting = true;
                    Invoke("StartCheck", 2f);
                }
                print("XD");
            }
            else if (!pDetect.detected)
            {
                if (!IsInvoking(nameof(SetIdleState)))
                {
                    Invoke(nameof(SetIdleState), idleTime[Random.Range(0, idleTime.Length)]);
                }
                horizontalVelocity = speed;
            }
        }
        private void LateUpdate() => anim.SetBool("Idle", pDetect.detected || isIdle);
        private void FixedUpdate()
        {
            if (pDetect.detected || (isIdle && !pDetect.detected && !idleShooting)) { rigid.SetVelocity(0f, 0f); rigid.gravityScale = 0; }
            else if (!pDetect.detected && !idleShooting)
            {
                //rigid.gravityScale = 1;
                if (pDetect.detected) efd.SetOnGroundVelocity(horizontalVelocity * 2f);
                else efd.SetOnGroundVelocity(speed);
            }
        }

        #endregion
        private void SetIdleState()
        {
            isIdle = !true;
        }
        private void OnDamage(float side)
        {
            if (!pDetect.detected)
            {
                if (side < transform.position.x && efd.facingRight)
                {
                    efd.Flip();
                }
                else if (side > transform.position.x && !efd.facingRight)
                {
                    efd.Flip();
                }
            }
        }

        void StartCheck() => idleShooting = false;
        public void ShootEvent()
        {
            foreach (Transform element in bulletsPool.ShootPoint)
            {
                bulletsPool.ActiveNextPoolObject();
            }
        }
    }
}