using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class Evir : EnemyBase<PlayerDetector>
    {
        [SerializeField] protected Pool bulletsPool;
        [SerializeField] protected LayerMask layerMask;
        [SerializeField] protected float groundAware;
        private int dir = 1;
        bool isAttacking = false;
        protected void Start() => CurrentSpeed = speed;
        protected virtual void Update()
        {
            if (pDetect.IsDetected)
            {
                if (pDetect.Player.transform.position.x < transform.position.x && transform.localScale.x > 0)
                {
                    transform.localScale = new Vector2(-1f, 1f);
                }
                else if (pDetect.Player.transform.position.x > transform.position.x && transform.localScale.x < 0)
                {
                    transform.localScale = new Vector3(1f, 1f);
                }
            }
            if (Physics2D.Raycast(transform.position, Vector2.up * dir, groundAware, layerMask))
                dir *= -1;
        }
        private void LateUpdate()
        {
            Anim.SetBool("Attack", isAttacking);
        }
        protected void FixedUpdate() => base.SetVelocity(new Vector2(0f, CurrentSpeed * dir));
        protected new void OnEnable()
        {
            base.OnEnable();
            pDetect.OnDetection += Attack;
            pDetect.OnOut += OnPlayerExit;
        }
        protected void OnDisable()
        {
            pDetect.OnDetection -= Attack;
            pDetect.OnOut -= OnPlayerExit;
        }
        protected void Attack()
        {
            CurrentSpeed = 0;
            isAttacking = true;
        }
        protected virtual void OnPlayerExit()
        {
            CurrentSpeed = speed;
            isAttacking = false;
        }
        public virtual void Animation_Shoot()
        {
        }
    }
}