using System.Collections;
using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class AtomicIA : ViolaAI
    {
        [SerializeField] protected float cooldownTime;
        [SerializeField] protected Pool pool;
        bool isChangingDirection;
        Vector2 playerDirection;
        float elapsedTime;
        protected Coroutine attackCoroutine;
        protected override void OnEnable()
        {
            pDetect.OnDetection += Attack;
            pDetect.OnOut += StopAttack;
        }
        private new void OnDisable()
        {
            pDetect.OnDetection -= Attack;
            pDetect.OnOut -= StopAttack;
        }
        protected override void Update()
        {
            if (pDetect.IsDetected)
            {
                elapsedTime += Time.deltaTime;
                if (!isChangingDirection)
                {
                    playerDirection = pDetect.PlayerDirection(transform.position);
                    isChangingDirection = true;
                }
                direction = Vector2.Lerp(direction, playerDirection, elapsedTime / .5f);
                if (elapsedTime >= .5f)
                {
                    isChangingDirection = false;
                    elapsedTime = 0;
                }
            }
            else
                base.Update();
        }
        protected virtual void Attack()
        {
            CurrentSpeed = speed / 2;
            attackCoroutine = StartCoroutine(StartAttacking());
            Anim.SetBool("Attack", true);
        }

        void StopAttack()
        {
            CurrentSpeed = speed;
            StopCoroutine(attackCoroutine);
            Anim.SetBool("Attack", false);
        }
        protected virtual IEnumerator StartAttacking()
        {
            while (pDetect.IsDetected)
            {
                yield return new WaitForSeconds(cooldownTime);
                pool.EnableNextPoolObject();
            }
        }
    }
}
