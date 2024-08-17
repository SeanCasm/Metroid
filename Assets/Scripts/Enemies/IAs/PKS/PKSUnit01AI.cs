using System.Collections;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class PKSUnit01AI : PKSUnitAI
    {
        [SerializeField] Pool bulletsPool;
        private Vector2 patrolingTarget, attackTarget;
        private bool isAttacking;
        private new void Awake()
        {
            base.Awake();
            direction = (patrolingTarget - (Vector2)transform.position).normalized;
        }
        private new void Update()
        {
            base.Update();
            switch (currentState)
            {
                case State.Follow:

                    if (Vector2.Distance(transform.position, attackTarget) < .1f)
                    {
                        if (CurrentSpeed != 0)
                            OnPlayerPositionReached();
                    }
                    break;
                case State.Attack:

                    break;
            }
        }
        void FixedUpdate()
        {
            switch (currentState)
            {
                case State.Idle:
                    base.SetVelocity(direction * CurrentSpeed);
                    break;
                case State.Attack:
                    base.SetVelocity(Vector2.zero);
                    break;
                case State.Follow:
                    base.SetVelocity(CurrentSpeed * direction);
                    break;
            }
        }
        void OnPlayerPositionReached()
        {
            currentState = State.Attack;
            CurrentSpeed = 0;
        }
        protected override void OnPlayerDetected()
        {
            base.OnPlayerDetected();
            pDetect.Pause = true;
            CurrentSpeed = chasingSpeed;
            attackTarget = pDetect.Controller.TransformCenter + Vector3.up * .24f;
            direction = (attackTarget - (Vector2)transform.position).normalized;
        }
        protected new void LateUpdate()
        {
            base.LateUpdate();
            Anim.SetBool("Idle", currentState == State.Idle);
        }
        protected void Animation_Attack()
        {
            if (isAttacking && pDetect.IsDetected)
                return;
            isAttacking = true;
            StartCoroutine(LaserAttack());
        }
        private IEnumerator LaserAttack()
        {
            base.PlayAttackClip();
            yield return new WaitForSeconds(.15f);
            bulletsPool.EnableNextPoolObject(pDetect.GetPlayerDirection());
            yield return new WaitForSeconds(.15f);
            bulletsPool.EnableNextPoolObject(pDetect.GetPlayerDirection());
            yield return new WaitForSeconds(1f);

            currentState = State.Idle;
            isAttacking = false;
            pDetect.Pause = false;
            if (pDetect.IsDetected)
                OnPlayerDetected();
        }
    }
}