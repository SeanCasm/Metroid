using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{

    public class ScizerIA : EnemyGrounded
    {
        [SerializeField] GameObject scizerBulltet;
        [SerializeField] Transform[] shootPoints;
        private Throw pF;
        private bool isAttacking;
        private new void OnEnable()
        {
            base.OnEnable();
            pDetect.OnDetection += SetAttack;
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= SetAttack;
        }
        private void Update()
        {
            if (!isAttacking)
            {
                base.UpdateCheck();
                if (wallInFront)
                    Animation_Flip();
            }
        }
        protected override void FlipEnd()
        {
            CurrentSpeed = speed;
            base.FlipEnd();
        }
        private void FixedUpdate()
        {
            if (!isAttacking)
            {
                base.OnFixedUpdate();
            }
            else
                base.SetVelocity(Vector2.zero);
        }
        private void LateUpdate()
        {
            Anim.SetBool("isAttacking", isAttacking);
        }
        public void Attack()
        {
            if (pDetect.GetPlayerTransformCenter().x < transform.position.x) ThrowPrefab(1);
            else if (pDetect.GetPlayerTransformCenter().x > transform.position.x) ThrowPrefab(0);
        }
        private void ThrowPrefab(int shootPoint)
        {
            GameObject mb = Instantiate(scizerBulltet, shootPoints[shootPoint].position, Quaternion.identity) as GameObject;
            pF = mb.GetComponent<Throw>();
            pF.ThrowPrefab(shootPoints[shootPoint], pDetect.GetPlayerTransformCenter());
        }
        private void SetAttack()
        {
            isAttacking = true;
        }
        private void StopAttack()
        {
            isAttacking = pDetect.IsDetected;
        }
    }
}