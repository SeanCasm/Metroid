using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.IA
{

    public class ScizerIA : EnemyGrounded
    {
        [SerializeField] GameObject scizerBulltet;
        [SerializeField] Transform[] shootPoints;
        Throw pF;
        bool attacking;
        private new void OnEnable()
        {
            base.OnEnable();
            pDetect.OnDetection += SetAttack;
            pDetect.OnOut += StopAttack;
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= SetAttack;
            pDetect.OnOut -= StopAttack;
        }
        new void Awake()
        {
            base.Awake();
        }
        private void FixedUpdate()
        {
            if (!attacking)
                rigid.velocity = velocity;
            else
                rigid.velocity = Vector2.zero;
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
            attacking = true;
            anim.SetBool("Attacking", true);
        }
        private void StopAttack()
        {
            attacking = false;
            anim.SetBool("Attacking", false);
        }
    }
}