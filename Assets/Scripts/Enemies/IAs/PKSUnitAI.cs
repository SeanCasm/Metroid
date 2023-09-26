using System.Collections;
using MetroidDX.Game;
using MetroidDX.Game.Utils;
using UnityEngine;

namespace MetroidDX.Enemies
{
    [RequireComponent(typeof(PlatformComplement))]
    public class PKSUnitAI : EnemyBase
    {
        [SerializeField] protected float distanceToAttack;
        protected Vector3 direction, initialPoint;
        protected State currentState = State.Patrol;
        protected Vector2 PlayerDirection =>
            pDetect.GetPlayerTransformCenter() - transform.position;
        protected float PlayerDistance =>
            Vector2.Distance(transform.position, pDetect.GetPlayerTransformCenter());
        private PlatformComplement platform;
        private bool isAttacking;
        protected void Awake()
        {
            base.Awake();
            platform = GetComponent<PlatformComplement>();
            initialPoint = transform.position;
            direction = platform.Init(speed);
        }
        protected new void OnEnable()
        {
            pDetect.OnDetection += StartFollow;
        }
        protected void OnDisable()
        {
            pDetect.OnDetection -= StartFollow;
        }
        protected void Update()
        {
            switch (currentState)
            {
                case State.Patrol:
                    platform.CheckUpdate();
                    break;
                case State.Follow:
                    if (PlayerDistance <= distanceToAttack)
                        currentState = State.Attack;
                    break;
                case State.Attack:
                    if (PlayerDistance > distanceToAttack && !isAttacking)
                        currentState = State.Follow;
                    break;
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.black;
            Gizmos.DrawWireSphere(transform.position, distanceToAttack);
        }
        private void StartFollow()
        {
            currentState = State.Follow;
            OnPlayerDetected();
        }
        protected virtual void OnPlayerDetected()
        {
            currentState = PlayerDistance <= distanceToAttack ? State.Attack : State.Follow;
        }
        protected void FixedUpdate()
        {
            switch (currentState)
            {
                case State.Patrol:
                    currentSpeed = speed;
                    base.SetVelocity(platform.GetVelocity);
                    break;
                case State.Attack:
                    currentSpeed = 0;
                    base.SetVelocity(Vector2.zero);
                    break;
                case State.Follow:
                    currentSpeed = speed * 1.3f;
                    base.SetVelocity(currentSpeed * PlayerDirection);
                    break;
            }
        }
        protected void LateUpdate()
        {
            anim.SetBool("Attack", currentState == State.Attack);
        }
        protected virtual void Animation_Attack()
        {
            isAttacking = false;
        }
        protected virtual void Animation_StartAttack()
        {
            isAttacking = true;
        }

        protected enum State
        {
            Patrol, Attack, Follow
        }
    }
}
