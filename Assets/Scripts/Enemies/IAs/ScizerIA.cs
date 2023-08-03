using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.IA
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
                base.UpdateCheck();
        }
        private void FixedUpdate()
        {
            if (!isAttacking)
            {
                base.OnFixedUpdate();
                rigid.velocity = velocity;
            }
            else
                rigid.velocity = Vector2.zero;
        }
        private void LateUpdate()
        {
            anim.SetBool("isAttacking", isAttacking);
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
            isAttacking = pDetect.detected;
        }
    }
}