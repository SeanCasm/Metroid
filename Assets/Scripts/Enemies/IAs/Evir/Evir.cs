using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MetroidDX.Enemies.IA
{
    public class Evir : EnemyBase
    {
        [SerializeField] protected Pool bulletsPool;
        [SerializeField] protected LayerMask layerMask;
        [SerializeField] protected float groundAware;
        private int dir = 1;
        protected void Start() => currentSpeed = speed;
        protected virtual void Update()
        {
            if (pDetect.Detected)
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
        protected void FixedUpdate() => base.SetVelocity(new Vector2(0f, currentSpeed * dir));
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
            anim.SetBool("Attack", true);
        }
        protected void OnPlayerExit()
        {
            anim.SetBool("Attack", false);
        }
        public virtual void Animation_Shoot()
        {
        }
    }
}