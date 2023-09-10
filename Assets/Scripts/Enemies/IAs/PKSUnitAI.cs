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
        [SerializeField] protected float beamAvoidance = .32f;
        [SerializeField] LayerMask playerBeamLayer;
        protected Vector3 direction, initialPoint;
        protected State currentState = State.Patrol;
        protected State prevState;
        protected Vector2 PlayerDirection =>
            pDetect.GetPlayerTransformCenter() - transform.position;
        protected float PlayerDistance =>
            Vector2.Distance(transform.position, pDetect.GetPlayerTransformCenter());
        private PlatformComplement platform;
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
            EvadeAttacksFromPlayer();

            if (currentState != State.Evade && pDetect.detected)
                OnPlayerDetected();
            else if (currentState == State.Restart)
            {
                if (Vector2.Distance(transform.position, initialPoint) <= 0.01f)
                {
                    transform.position = initialPoint;
                    currentState = State.Patrol;
                }
            }
            else if (currentState == State.Patrol)
                platform.CheckUpdate();
        }
        protected virtual void EvadeAttacksFromPlayer()
        {
            Collider2D coll = Physics2D.OverlapCircle(transform.position, beamAvoidance, playerBeamLayer, 0, 1);

            if (coll == null) return;
            if (currentState == State.Evade) return;
            // Vector3 rotatedDirection = Quaternion.Euler(0, 0, 90) * coll.GetComponent<Weapon>().direction;
            // direction = rotatedDirection.normalized;
            // prevState = currentState;
            // currentState = State.Evade;
            // Invoke(nameof(StopEvasion), 2.3f);
        }
        private void StopEvasion()
        {
            currentState = prevState;
        }
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.black;
            Gizmos.DrawWireSphere(transform.position, beamAvoidance);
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
                    currentSpeed = speed;
                    base.SetVelocity(currentSpeed * PlayerDirection);
                    break;
                case State.Evade:
                    currentSpeed = speed * 1.85f;
                    base.SetVelocity(currentSpeed * direction);
                    break;
                case State.Restart:
                    currentSpeed = speed * 1.35f;
                    direction = (transform.position - initialPoint).normalized;
                    base.SetVelocity(currentSpeed * direction);
                    break;
            }
        }
        protected void LateUpdate()
        {
            anim.SetBool("Attack", currentState == State.Attack);
        }

        private void StartFollow()
        {
            // currentState = State.Follow;
        }
        protected virtual void Animation_Attack()
        {

        }

        protected void BackToPatrol()
        {
            currentState = State.Restart;
            direction = platform.direction;
        }

        protected enum State
        {
            Patrol, Attack, Follow, Evade, Restart
        }
    }
}
